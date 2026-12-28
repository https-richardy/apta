namespace Apta.Tests.Unit.Handlers;

public sealed class ProposalCreationHandlerTests
{
    private readonly Fixture _fixture = new();
    private readonly Mock<IProposalRepository> _repository = new();
    private readonly Mock<ICustomerRepository> _customerRepository = new();
    private readonly Mock<IOfferRepository> _offerRepository = new();
    private readonly Mock<IAdministratorRepository> _administratorRepository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IMapper> _mapper = new();

    [Fact(DisplayName = "when the customer does not exist, failure result is returned and the proposal is not persisted")]
    public async Task When_HandleAsync_IsCalled_WithUnknownCustomer_Then_FailureResultIsReturned()
    {
        /* arrange: create a valid request and configure an empty customer lookup */
        var request = _fixture.Build<ProposalCreationScheme>()
            .With(proposal => proposal.CustomerId, "customer_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(proposal => proposal.OfferId, "offer_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(proposal => proposal.CreditAmount, 250000m)
            .Create();

        _customerRepository.Setup(repository => repository.FilterCustomersAsync(It.IsAny<CustomerFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        var handler = new ProposalCreationHandler(_repository.Object, _customerRepository.Object, _offerRepository.Object, _administratorRepository.Object, _unitOfWork.Object, _mapper.Object);

        /* act: handle the creation request */
        var result = await handler.HandleAsync(request, TestContext.Current.CancellationToken);

        /* assert: verify failure result */
        Assert.False(result.IsSuccess);
        Assert.Equal(CustomerErrors.DoesNotExist, result.Error);

        /* assert: verify no persistence happens */
        _repository.Verify(repository => repository.InsertAsync(It.IsAny<Proposal>(), It.IsAny<InsertionBehavior>(), It.IsAny<CancellationToken>()), Times.Never);
        _unitOfWork.Verify(unit => unit.TransactionAsync(It.IsAny<CancellationToken>(), It.IsAny<Func<CancellationToken, Task<ProposalScheme>>>()), Times.Never);
    }

    [Fact(DisplayName = "when the offer does not exist or is inactive, failure result is returned and the proposal is not persisted")]
    public async Task When_HandleAsync_IsCalled_WithUnknownOffer_Then_FailureResultIsReturned()
    {
        /* arrange: create a valid request, an existing customer and an empty offer lookup */
        var request = _fixture.Build<ProposalCreationScheme>()
            .With(proposal => proposal.CustomerId, "customer_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(proposal => proposal.OfferId, "offer_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(proposal => proposal.CreditAmount, 250000m)
            .Create();

        var customer = _fixture.Build<Customer>()
            .With(entity => entity.Id, request.CustomerId)
            .With(entity => entity.IsDeleted, false)
            .Create();

        _customerRepository.Setup(repository => repository.FilterCustomersAsync(It.IsAny<CustomerFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([customer]);

        _offerRepository.Setup(repository => repository.FilterOffersAsync(It.IsAny<OfferFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        var handler = new ProposalCreationHandler(_repository.Object, _customerRepository.Object, _offerRepository.Object, _administratorRepository.Object, _unitOfWork.Object, _mapper.Object);

        /* act: handle the creation request */
        var result = await handler.HandleAsync(request, TestContext.Current.CancellationToken);

        /* assert: verify failure result */
        Assert.False(result.IsSuccess);
        Assert.Equal(OfferErrors.DoesNotExist, result.Error);

        /* assert: verify no persistence happens */
        _repository.Verify(repository => repository.InsertAsync(It.IsAny<Proposal>(), It.IsAny<InsertionBehavior>(), It.IsAny<CancellationToken>()), Times.Never);
        _unitOfWork.Verify(unit => unit.TransactionAsync(It.IsAny<CancellationToken>(), It.IsAny<Func<CancellationToken, Task<ProposalScheme>>>()), Times.Never);
    }

    [Fact(DisplayName = "when the credit amount is outside the offer range, failure result is returned and the proposal is not persisted")]
    public async Task When_HandleAsync_IsCalled_WithCreditAmountOutsideOfferRange_Then_FailureResultIsReturned()
    {
        /* arrange: create a request above the offer range with an existing customer and offer */
        var request = _fixture.Build<ProposalCreationScheme>()
            .With(proposal => proposal.CustomerId, "customer_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(proposal => proposal.OfferId, "offer_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(proposal => proposal.CreditAmount, 900000m)
            .Create();

        var customer = _fixture.Build<Customer>()
            .With(entity => entity.Id, request.CustomerId)
            .With(entity => entity.IsDeleted, false)
            .Create();

        var offer = _fixture.Build<Offer>()
            .With(entity => entity.Id, request.OfferId)
            .With(entity => entity.MinimumCreditAmount, 50000m)
            .With(entity => entity.MaximumCreditAmount, 500000m)
            .With(entity => entity.IsActive, true)
            .With(entity => entity.IsDeleted, false)
            .Create();

        _customerRepository.Setup(repository => repository.FilterCustomersAsync(It.IsAny<CustomerFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([customer]);

        _offerRepository.Setup(repository => repository.FilterOffersAsync(It.IsAny<OfferFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([offer]);

        var handler = new ProposalCreationHandler(_repository.Object, _customerRepository.Object, _offerRepository.Object, _administratorRepository.Object, _unitOfWork.Object, _mapper.Object);

        /* act: handle the creation request */
        var result = await handler.HandleAsync(request, TestContext.Current.CancellationToken);

        /* assert: verify failure result */
        Assert.False(result.IsSuccess);
        Assert.Equal(ProposalErrors.CreditAmountOutsideOfferRange, result.Error);

        /* assert: verify no persistence happens */
        _repository.Verify(repository => repository.InsertAsync(It.IsAny<Proposal>(), It.IsAny<InsertionBehavior>(), It.IsAny<CancellationToken>()), Times.Never);
        _unitOfWork.Verify(unit => unit.TransactionAsync(It.IsAny<CancellationToken>(), It.IsAny<Func<CancellationToken, Task<ProposalScheme>>>()), Times.Never);
    }

    [Fact(DisplayName = "when customer and offer exist, the proposal snapshot is persisted in negotiation with installment and total cost")]
    public async Task When_HandleAsync_IsCalled_WithExistingCustomerAndOffer_Then_ProposalSnapshotIsPersisted()
    {
        /* arrange: create a valid request and the existing customer, offer and administrator */
        var request = _fixture.Build<ProposalCreationScheme>()
            .With(proposal => proposal.CustomerId, "customer_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(proposal => proposal.OfferId, "offer_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(proposal => proposal.CreditAmount, 100000m)
            .Create();

        var customer = _fixture.Build<Customer>()
            .With(entity => entity.Id, request.CustomerId)
            .With(entity => entity.Name, "Maria Silva")
            .With(entity => entity.IsDeleted, false)
            .Create();

        var administrator = _fixture.Build<Administrator>()
            .With(entity => entity.Id, "administrator_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(entity => entity.Name, "Embracon")
            .With(entity => entity.IsDeleted, false)
            .Create();

        var offer = _fixture.Build<Offer>()
            .With(entity => entity.Id, request.OfferId)
            .With(entity => entity.AdministratorId, administrator.Id)
            .With(entity => entity.MinimumCreditAmount, 50000m)
            .With(entity => entity.MaximumCreditAmount, 500000m)
            .With(entity => entity.TermInMonths, 80)
            .With(entity => entity.IsActive, true)
            .With(entity => entity.IsDeleted, false)
            .Create();

        var proposal = _fixture.Build<Proposal>()
            .With(entity => entity.CustomerId, customer.Id)
            .With(entity => entity.Stage, Stage.Negotiation)
            .With(entity => entity.TermInMonths, 80)
            .With(entity => entity.CommonFund, 1250m)
            .With(entity => entity.AdministrationFee, 231.25m)
            .With(entity => entity.ReserveFund, 12.50m)
            .With(entity => entity.Insurance, 6.25m)
            .Create();

        var scheme = _fixture.Build<ProposalScheme>()
            .With(entity => entity.CustomerId, customer.Id)
            .With(entity => entity.Stage, Stage.Negotiation)
            .Create();

        _customerRepository.Setup(repository => repository.FilterCustomersAsync(It.IsAny<CustomerFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([customer]);

        _offerRepository.Setup(repository => repository.FilterOffersAsync(It.IsAny<OfferFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([offer]);

        _administratorRepository.Setup(repository => repository.FilterAdministratorsAsync(It.IsAny<AdministratorFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([administrator]);

        _mapper.Setup(mapper => mapper.Map<Proposal>(It.IsAny<(Customer, Administrator, Offer, decimal)>()))
            .Returns(proposal);

        _repository.Setup(repository => repository.InsertAsync(proposal, It.IsAny<InsertionBehavior>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(proposal);

        _mapper.Setup(mapper => mapper.Map<ProposalScheme>(proposal))
            .Returns(scheme);

        _unitOfWork.Setup(unit => unit.TransactionAsync(It.IsAny<CancellationToken>(), It.IsAny<Func<CancellationToken, Task<ProposalScheme>>>()))
            .Returns((CancellationToken token, Func<CancellationToken, Task<ProposalScheme>> action) => action(token));

        var handler = new ProposalCreationHandler(_repository.Object, _customerRepository.Object, _offerRepository.Object, _administratorRepository.Object, _unitOfWork.Object, _mapper.Object);

        /* act: handle the creation request */
        var result = await handler.HandleAsync(request, TestContext.Current.CancellationToken);

        /* assert: verify success result in negotiation */
        Assert.True(result.IsSuccess);
        Assert.Equal(scheme, result.Data);
        Assert.Equal(Stage.Negotiation, proposal.Stage);

        /* assert: verify installment composition and total cost were frozen on the snapshot */
        Assert.Equal(1500m, proposal.Installment);
        Assert.Equal(120000m, proposal.TotalCost);

        /* assert: verify the proposal was persisted inside a transaction */
        _repository.Verify(repository => repository.InsertAsync(proposal, It.IsAny<InsertionBehavior>(), It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWork.Verify(unit => unit.TransactionAsync(It.IsAny<CancellationToken>(), It.IsAny<Func<CancellationToken, Task<ProposalScheme>>>()), Times.Once);
    }
}
