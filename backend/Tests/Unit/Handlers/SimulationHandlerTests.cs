namespace Apta.Tests.Unit.Handlers;

public sealed class SimulationHandlerTests
{
    private readonly Fixture _fixture = new();
    private readonly Mock<IOfferRepository> _offerRepository = new();
    private readonly Mock<IAdministratorRepository> _administratorRepository = new();
    private readonly Mock<ICustomerRepository> _customerRepository = new();
    private readonly Mock<ISimulationRepository> _simulationRepository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly IMapper _mapper = new MapperConfiguration(configuration => configuration.AddProfile<SimulationMapping>()).CreateMapper();

    [Fact(DisplayName = "when an identified customer simulates an eligible offer, the installment composition is calculated and the customer is returned")]
    public async Task When_HandleAsync_IsCalled_WithIdentifiedCustomerAndEligibleOffer_Then_InstallmentCompositionAndCustomerAreReturned()
    {
        /* arrange: create the simulation request, the customer, the administrator and the eligible offer */
        var request = _fixture.Build<SimulationScheme>()
            .With(simulation => simulation.Document, "123.456.789-09")
            .With(simulation => simulation.Phone, (string?)null)
            .With(simulation => simulation.Asset, Assets.RealEstate)
            .With(simulation => simulation.CreditAmount, 100000m)
            .With(simulation => simulation.TermInMonths, (int?)null)
            .With(simulation => simulation.MaximumInstallment, (decimal?)null)
            .Create();

        var customer = _fixture.Build<Customer>()
            .With(entity => entity.Id, "customer_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(entity => entity.Name, "Maria Silva")
            .With(entity => entity.Document, "12345678909")
            .With(entity => entity.IsDeleted, false)
            .Create();

        var administrator = _fixture.Build<Administrator>()
            .With(entity => entity.Id, "administrator_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(entity => entity.Name, "Embracon")
            .With(entity => entity.IsDeleted, false)
            .Create();

        var offer = _fixture.Build<Offer>()
            .With(entity => entity.Id, "offer_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(entity => entity.AdministratorId, administrator.Id)
            .With(entity => entity.Description, "free, fixed and embedded bids are accepted")
            .With(entity => entity.Asset, Assets.RealEstate)
            .With(entity => entity.Bids, Bids.Free | Bids.Fixed | Bids.Embedded)
            .With(entity => entity.TermInMonths, 80)
            .With(entity => entity.MinimumCreditAmount, 50000m)
            .With(entity => entity.MaximumCreditAmount, 500000m)
            .With(entity => entity.AdministrationFeeRate, 18.5m)
            .With(entity => entity.AdvanceAdministrationFeeRate, 2m)
            .With(entity => entity.ReserveFundRate, 1m)
            .With(entity => entity.InsuranceRate, 0.5m)
            .With(entity => entity.CommissionRate, 4m)
            .With(entity => entity.IsActive, true)
            .With(entity => entity.IsDeleted, false)
            .Create();

        /* arrange: configure the repositories and capture the filters they receive */
        var customerFilters = default(CustomerFilters);
        var offerFilters = default(OfferFilters);
        var administratorFilters = default(AdministratorFilters);

        _customerRepository.Setup(repository => repository.FilterCustomersAsync(It.IsAny<CustomerFilters>(), It.IsAny<CancellationToken>()))
            .Callback((CustomerFilters filters, CancellationToken _) => customerFilters = filters)
            .ReturnsAsync([customer]);

        _offerRepository.Setup(repository => repository.FilterOffersAsync(It.IsAny<OfferFilters>(), It.IsAny<CancellationToken>()))
            .Callback((OfferFilters filters, CancellationToken _) => offerFilters = filters)
            .ReturnsAsync([offer]);

        _administratorRepository.Setup(repository => repository.FilterAdministratorsAsync(It.IsAny<AdministratorFilters>(), It.IsAny<CancellationToken>()))
            .Callback((AdministratorFilters filters, CancellationToken _) => administratorFilters = filters)
            .ReturnsAsync([administrator]);

        /* arrange: configure the simulation persistence inside a transaction */
        _simulationRepository.Setup(repository => repository.FilterSimulationsAsync(It.IsAny<SimulationFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        _simulationRepository.Setup(repository => repository.InsertAsync(It.IsAny<Simulation>(), It.IsAny<InsertionBehavior>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Simulation simulation, InsertionBehavior _, CancellationToken _) =>
            {
                simulation.Id = "simulation_d3TjZUiCvu32Uq2LiapbNWjKa";
                simulation.CreatedAt = DateTime.UtcNow;

                return simulation;
            });

        _unitOfWork.Setup(unit => unit.TransactionAsync(It.IsAny<CancellationToken>(), It.IsAny<Func<CancellationToken, Task<SimulationResultScheme>>>()))
            .Returns((CancellationToken token, Func<CancellationToken, Task<SimulationResultScheme>> action) => action(token));

        var handler = new SimulationHandler(_offerRepository.Object, _administratorRepository.Object, _customerRepository.Object, _simulationRepository.Object, _unitOfWork.Object, _mapper);

        /* act: handle the simulation request */
        var result = await handler.HandleAsync(request, TestContext.Current.CancellationToken);

        /* assert: verify the success result carries the identified customer */
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data);
        Assert.Equal(customer.Id, result.Data.CustomerId);
        Assert.Equal(customer.Name, result.Data.CustomerName);

        /* assert: verify the simulated asset and credit amount are echoed back */
        Assert.Equal(Assets.RealEstate, result.Data.Asset);
        Assert.Equal(100000m, result.Data.CreditAmount);

        /* assert: verify the single ranked offer identifies the offer and its administrator */
        var simulatedOffer = Assert.Single(result.Data.Offers);

        Assert.Equal(offer.Id, simulatedOffer.OfferId);
        Assert.Equal(administrator.Id, simulatedOffer.AdministratorId);
        Assert.Equal(administrator.Name, simulatedOffer.AdministratorName);
        Assert.Equal(offer.Description, simulatedOffer.Description);

        /* assert: verify the offer echoes the offer terms and the simulated credit */
        Assert.Equal(Assets.RealEstate, simulatedOffer.Asset);
        Assert.Equal(Bids.Free | Bids.Fixed | Bids.Embedded, simulatedOffer.Bids);
        Assert.Equal(80, simulatedOffer.TermInMonths);
        Assert.Equal(100000m, simulatedOffer.CreditAmount);

        /* assert: verify the golden installment composition */
        Assert.Equal(1250.00m, simulatedOffer.CommonFund);
        Assert.Equal(231.25m, simulatedOffer.AdministrationFee);
        Assert.Equal(12.50m, simulatedOffer.ReserveFund);
        Assert.Equal(6.25m, simulatedOffer.Insurance);

        /* assert: verify the installment is the sum of its four components, with the advance fee outside it */
        Assert.Equal(1500.00m, simulatedOffer.Installment);
        Assert.Equal(simulatedOffer.CommonFund + simulatedOffer.AdministrationFee + simulatedOffer.ReserveFund + simulatedOffer.Insurance, simulatedOffer.Installment);
        Assert.Equal(2000.00m, simulatedOffer.AdvanceAdministrationFee);

        /* assert: verify the total cost and the commission */
        Assert.Equal(120000.00m, simulatedOffer.TotalCost);
        Assert.Equal(4000.00m, simulatedOffer.Commission);

        /* assert: verify the customer lookup filters by the informed document and ignores deleted customers */
        Assert.NotNull(customerFilters);
        Assert.Equal("12345678909", customerFilters.Document);
        Assert.Equal(false, customerFilters.IsDeleted);

        /* assert: verify the offer eligibility filters carry the asset and the credit amount */
        Assert.NotNull(offerFilters);
        Assert.Equal(Assets.RealEstate, offerFilters.Asset);
        Assert.Equal(100000m, offerFilters.CreditAmount);

        /* assert: verify only active, not deleted offers are eligible and every match is brought back */
        Assert.Equal(true, offerFilters.IsActive);
        Assert.Equal(false, offerFilters.IsDeleted);
        Assert.Equal(1, offerFilters.Pagination!.PageNumber);
        Assert.Equal(1000, offerFilters.Pagination!.PageSize);

        /* assert: verify only not deleted administrators are considered */
        Assert.NotNull(administratorFilters);
        Assert.Equal(false, administratorFilters.IsDeleted);
    }

    [Fact(DisplayName = "when offers tie on total cost, the ranking breaks the tie by installment and then by offer identifier")]
    public async Task When_HandleAsync_IsCalled_WithTiedTotalCosts_Then_ItemsAreRankedByInstallmentAndOfferId()
    {
        /* arrange: create the simulation request and the administrator behind every offer */
        var request = _fixture.Build<SimulationScheme>()
            .With(simulation => simulation.Document, (string?)null)
            .With(simulation => simulation.Phone, (string?)null)
            .With(simulation => simulation.Asset, Assets.LightVehicle)
            .With(simulation => simulation.CreditAmount, 12000m)
            .With(simulation => simulation.TermInMonths, (int?)null)
            .With(simulation => simulation.MaximumInstallment, (decimal?)null)
            .Create();

        var administrator = _fixture.Build<Administrator>()
            .With(entity => entity.Id, "administrator_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(entity => entity.Name, "Embracon")
            .With(entity => entity.IsDeleted, false)
            .Create();

        /* arrange: create offers tying on total cost, plus a more expensive one, out of ranking order */
        var expensiveOffer = _fixture.Build<Offer>()
            .With(entity => entity.Id, "offer_expensive")
            .With(entity => entity.AdministratorId, administrator.Id)
            .With(entity => entity.Asset, Assets.LightVehicle)
            .With(entity => entity.Bids, Bids.Free)
            .With(entity => entity.TermInMonths, 12)
            .With(entity => entity.AdministrationFeeRate, 12m)
            .With(entity => entity.AdvanceAdministrationFeeRate, 0m)
            .With(entity => entity.ReserveFundRate, 0m)
            .With(entity => entity.InsuranceRate, 0m)
            .With(entity => entity.CommissionRate, 0m)
            .With(entity => entity.IsActive, true)
            .With(entity => entity.IsDeleted, false)
            .Create();

        var secondOffer = _fixture.Build<Offer>()
            .With(entity => entity.Id, "offer_b")
            .With(entity => entity.AdministratorId, administrator.Id)
            .With(entity => entity.Asset, Assets.LightVehicle)
            .With(entity => entity.Bids, Bids.Free)
            .With(entity => entity.TermInMonths, 12)
            .With(entity => entity.AdministrationFeeRate, 0m)
            .With(entity => entity.AdvanceAdministrationFeeRate, 0m)
            .With(entity => entity.ReserveFundRate, 0m)
            .With(entity => entity.InsuranceRate, 0m)
            .With(entity => entity.CommissionRate, 0m)
            .With(entity => entity.IsActive, true)
            .With(entity => entity.IsDeleted, false)
            .Create();

        var longerOffer = _fixture.Build<Offer>()
            .With(entity => entity.Id, "offer_longer")
            .With(entity => entity.AdministratorId, administrator.Id)
            .With(entity => entity.Asset, Assets.LightVehicle)
            .With(entity => entity.Bids, Bids.Free)
            .With(entity => entity.TermInMonths, 24)
            .With(entity => entity.AdministrationFeeRate, 0m)
            .With(entity => entity.AdvanceAdministrationFeeRate, 0m)
            .With(entity => entity.ReserveFundRate, 0m)
            .With(entity => entity.InsuranceRate, 0m)
            .With(entity => entity.CommissionRate, 0m)
            .With(entity => entity.IsActive, true)
            .With(entity => entity.IsDeleted, false)
            .Create();

        var firstOffer = _fixture.Build<Offer>()
            .With(entity => entity.Id, "offer_a")
            .With(entity => entity.AdministratorId, administrator.Id)
            .With(entity => entity.Asset, Assets.LightVehicle)
            .With(entity => entity.Bids, Bids.Free)
            .With(entity => entity.TermInMonths, 12)
            .With(entity => entity.AdministrationFeeRate, 0m)
            .With(entity => entity.AdvanceAdministrationFeeRate, 0m)
            .With(entity => entity.ReserveFundRate, 0m)
            .With(entity => entity.InsuranceRate, 0m)
            .With(entity => entity.CommissionRate, 0m)
            .With(entity => entity.IsActive, true)
            .With(entity => entity.IsDeleted, false)
            .Create();

        /* arrange: configure the offer and administrator repositories */
        _offerRepository.Setup(repository => repository.FilterOffersAsync(It.IsAny<OfferFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([expensiveOffer, secondOffer, longerOffer, firstOffer]);

        _administratorRepository.Setup(repository => repository.FilterAdministratorsAsync(It.IsAny<AdministratorFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([administrator]);

        /* arrange: configure the simulation persistence inside a transaction */
        _simulationRepository.Setup(repository => repository.FilterSimulationsAsync(It.IsAny<SimulationFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        _simulationRepository.Setup(repository => repository.InsertAsync(It.IsAny<Simulation>(), It.IsAny<InsertionBehavior>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Simulation simulation, InsertionBehavior _, CancellationToken _) =>
            {
                simulation.Id = "simulation_d3TjZUiCvu32Uq2LiapbNWjKa";
                simulation.CreatedAt = DateTime.UtcNow;

                return simulation;
            });

        _unitOfWork.Setup(unit => unit.TransactionAsync(It.IsAny<CancellationToken>(), It.IsAny<Func<CancellationToken, Task<SimulationResultScheme>>>()))
            .Returns((CancellationToken token, Func<CancellationToken, Task<SimulationResultScheme>> action) => action(token));

        var handler = new SimulationHandler(_offerRepository.Object, _administratorRepository.Object, _customerRepository.Object, _simulationRepository.Object, _unitOfWork.Object, _mapper);

        /* act: handle the simulation request */
        var result = await handler.HandleAsync(request, TestContext.Current.CancellationToken);

        /* assert: verify the ranking orders by total cost, then installment, then offer identifier */
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data);
        Assert.Equal(["offer_longer", "offer_a", "offer_b", "offer_expensive"], result.Data.Offers.Select(simulatedOffer => simulatedOffer.OfferId));

        /* assert: verify the tied total costs and the installments that break the tie */
        Assert.Equal([12000m, 12000m, 12000m, 13440m], result.Data.Offers.Select(simulatedOffer => simulatedOffer.TotalCost));
        Assert.Equal([500m, 1000m, 1000m, 1120m], result.Data.Offers.Select(simulatedOffer => simulatedOffer.Installment));
    }

    [Fact(DisplayName = "when a term and a maximum installment are informed, only offers with that exact term and an installment up to the ceiling are returned")]
    public async Task When_HandleAsync_IsCalled_WithTermAndMaximumInstallment_Then_OnlyMatchingOffersAreReturned()
    {
        /* arrange: create the simulation request with an exact term and an installment ceiling */
        var request = _fixture.Build<SimulationScheme>()
            .With(simulation => simulation.Document, (string?)null)
            .With(simulation => simulation.Phone, (string?)null)
            .With(simulation => simulation.Asset, Assets.RealEstate)
            .With(simulation => simulation.CreditAmount, 80000m)
            .With(simulation => simulation.TermInMonths, 80)
            .With(simulation => simulation.MaximumInstallment, 1000m)
            .Create();

        var administrator = _fixture.Build<Administrator>()
            .With(entity => entity.Id, "administrator_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(entity => entity.Name, "Embracon")
            .With(entity => entity.IsDeleted, false)
            .Create();

        /* arrange: create an offer at the ceiling, one above it and one with another term */
        var matchingOffer = _fixture.Build<Offer>()
            .With(entity => entity.Id, "offer_matching")
            .With(entity => entity.AdministratorId, administrator.Id)
            .With(entity => entity.Asset, Assets.RealEstate)
            .With(entity => entity.Bids, Bids.Free)
            .With(entity => entity.TermInMonths, 80)
            .With(entity => entity.AdministrationFeeRate, 0m)
            .With(entity => entity.AdvanceAdministrationFeeRate, 0m)
            .With(entity => entity.ReserveFundRate, 0m)
            .With(entity => entity.InsuranceRate, 0m)
            .With(entity => entity.CommissionRate, 0m)
            .With(entity => entity.IsActive, true)
            .With(entity => entity.IsDeleted, false)
            .Create();

        var aboveCeilingOffer = _fixture.Build<Offer>()
            .With(entity => entity.Id, "offer_above_ceiling")
            .With(entity => entity.AdministratorId, administrator.Id)
            .With(entity => entity.Asset, Assets.RealEstate)
            .With(entity => entity.Bids, Bids.Free)
            .With(entity => entity.TermInMonths, 80)
            .With(entity => entity.AdministrationFeeRate, 20m)
            .With(entity => entity.AdvanceAdministrationFeeRate, 0m)
            .With(entity => entity.ReserveFundRate, 0m)
            .With(entity => entity.InsuranceRate, 0m)
            .With(entity => entity.CommissionRate, 0m)
            .With(entity => entity.IsActive, true)
            .With(entity => entity.IsDeleted, false)
            .Create();

        var otherTermOffer = _fixture.Build<Offer>()
            .With(entity => entity.Id, "offer_other_term")
            .With(entity => entity.AdministratorId, administrator.Id)
            .With(entity => entity.Asset, Assets.RealEstate)
            .With(entity => entity.Bids, Bids.Free)
            .With(entity => entity.TermInMonths, 60)
            .With(entity => entity.AdministrationFeeRate, 0m)
            .With(entity => entity.AdvanceAdministrationFeeRate, 0m)
            .With(entity => entity.ReserveFundRate, 0m)
            .With(entity => entity.InsuranceRate, 0m)
            .With(entity => entity.CommissionRate, 0m)
            .With(entity => entity.IsActive, true)
            .With(entity => entity.IsDeleted, false)
            .Create();

        /* arrange: configure the offer and administrator repositories */
        _offerRepository.Setup(repository => repository.FilterOffersAsync(It.IsAny<OfferFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([aboveCeilingOffer, otherTermOffer, matchingOffer]);

        _administratorRepository.Setup(repository => repository.FilterAdministratorsAsync(It.IsAny<AdministratorFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([administrator]);

        /* arrange: configure the simulation persistence inside a transaction */
        _simulationRepository.Setup(repository => repository.FilterSimulationsAsync(It.IsAny<SimulationFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        _simulationRepository.Setup(repository => repository.InsertAsync(It.IsAny<Simulation>(), It.IsAny<InsertionBehavior>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Simulation simulation, InsertionBehavior _, CancellationToken _) =>
            {
                simulation.Id = "simulation_d3TjZUiCvu32Uq2LiapbNWjKa";
                simulation.CreatedAt = DateTime.UtcNow;

                return simulation;
            });

        _unitOfWork.Setup(unit => unit.TransactionAsync(It.IsAny<CancellationToken>(), It.IsAny<Func<CancellationToken, Task<SimulationResultScheme>>>()))
            .Returns((CancellationToken token, Func<CancellationToken, Task<SimulationResultScheme>> action) => action(token));

        var handler = new SimulationHandler(_offerRepository.Object, _administratorRepository.Object, _customerRepository.Object, _simulationRepository.Object, _unitOfWork.Object, _mapper);

        /* act: handle the simulation request */
        var result = await handler.HandleAsync(request, TestContext.Current.CancellationToken);

        /* assert: verify only the offer with the exact term and the installment at the ceiling remains */
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data);

        var simulatedOffer = Assert.Single(result.Data.Offers);

        Assert.Equal(matchingOffer.Id, simulatedOffer.OfferId);
        Assert.Equal(80, simulatedOffer.TermInMonths);
        Assert.Equal(1000m, simulatedOffer.Installment);
    }

    [Fact(DisplayName = "when the identified customer does not exist, a failure result is returned and no offer is simulated")]
    public async Task When_HandleAsync_IsCalled_WithUnknownCustomer_Then_FailureResultIsReturned()
    {
        /* arrange: create the simulation request identifying a customer by phone */
        var request = _fixture.Build<SimulationScheme>()
            .With(simulation => simulation.Document, (string?)null)
            .With(simulation => simulation.Phone, "11987654321")
            .With(simulation => simulation.Asset, Assets.RealEstate)
            .With(simulation => simulation.CreditAmount, 100000m)
            .With(simulation => simulation.TermInMonths, (int?)null)
            .With(simulation => simulation.MaximumInstallment, (decimal?)null)
            .Create();

        /* arrange: configure the customer repository to find nobody */
        _customerRepository.Setup(repository => repository.FilterCustomersAsync(It.IsAny<CustomerFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        /* arrange: configure the simulation persistence inside a transaction */
        _simulationRepository.Setup(repository => repository.FilterSimulationsAsync(It.IsAny<SimulationFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        _simulationRepository.Setup(repository => repository.InsertAsync(It.IsAny<Simulation>(), It.IsAny<InsertionBehavior>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Simulation simulation, InsertionBehavior _, CancellationToken _) =>
            {
                simulation.Id = "simulation_d3TjZUiCvu32Uq2LiapbNWjKa";
                simulation.CreatedAt = DateTime.UtcNow;

                return simulation;
            });

        _unitOfWork.Setup(unit => unit.TransactionAsync(It.IsAny<CancellationToken>(), It.IsAny<Func<CancellationToken, Task<SimulationResultScheme>>>()))
            .Returns((CancellationToken token, Func<CancellationToken, Task<SimulationResultScheme>> action) => action(token));

        var handler = new SimulationHandler(_offerRepository.Object, _administratorRepository.Object, _customerRepository.Object, _simulationRepository.Object, _unitOfWork.Object, _mapper);

        /* act: handle the simulation request */
        var result = await handler.HandleAsync(request, TestContext.Current.CancellationToken);

        /* assert: verify the failure result carries the simulation customer error */
        Assert.True(result.IsFailure);
        Assert.Equal(SimulationErrors.CustomerDoesNotExist, result.Error);

        /* assert: verify no offer or administrator lookup happens after the failure */
        _offerRepository.Verify(repository => repository.FilterOffersAsync(It.IsAny<OfferFilters>(), It.IsAny<CancellationToken>()), Times.Never);
        _administratorRepository.Verify(repository => repository.FilterAdministratorsAsync(It.IsAny<AdministratorFilters>(), It.IsAny<CancellationToken>()), Times.Never);

        /* assert: verify the failed simulation is not recorded */
        _simulationRepository.Verify(repository => repository.InsertAsync(It.IsAny<Simulation>(), It.IsAny<InsertionBehavior>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact(DisplayName = "when the informed document carries no digits, a failure result is returned and no customer lookup happens")]
    public async Task When_HandleAsync_IsCalled_WithDocumentWithoutDigits_Then_FailureResultIsReturned()
    {
        /* arrange: create the simulation request identifying a customer by a document without digits */
        var request = _fixture.Build<SimulationScheme>()
            .With(simulation => simulation.Document, "abc")
            .With(simulation => simulation.Phone, (string?)null)
            .With(simulation => simulation.Asset, Assets.RealEstate)
            .With(simulation => simulation.CreditAmount, 100000m)
            .With(simulation => simulation.TermInMonths, (int?)null)
            .With(simulation => simulation.MaximumInstallment, (decimal?)null)
            .Create();

        /* arrange: configure the simulation persistence inside a transaction */
        _simulationRepository.Setup(repository => repository.FilterSimulationsAsync(It.IsAny<SimulationFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        _simulationRepository.Setup(repository => repository.InsertAsync(It.IsAny<Simulation>(), It.IsAny<InsertionBehavior>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Simulation simulation, InsertionBehavior _, CancellationToken _) =>
            {
                simulation.Id = "simulation_d3TjZUiCvu32Uq2LiapbNWjKa";
                simulation.CreatedAt = DateTime.UtcNow;

                return simulation;
            });

        _unitOfWork.Setup(unit => unit.TransactionAsync(It.IsAny<CancellationToken>(), It.IsAny<Func<CancellationToken, Task<SimulationResultScheme>>>()))
            .Returns((CancellationToken token, Func<CancellationToken, Task<SimulationResultScheme>> action) => action(token));

        var handler = new SimulationHandler(_offerRepository.Object, _administratorRepository.Object, _customerRepository.Object, _simulationRepository.Object, _unitOfWork.Object, _mapper);

        /* act: handle the simulation request */
        var result = await handler.HandleAsync(request, TestContext.Current.CancellationToken);

        /* assert: verify the failure result carries the simulation customer error */
        Assert.True(result.IsFailure);
        Assert.Equal(SimulationErrors.CustomerDoesNotExist, result.Error);

        /* assert: verify no customer lookup happens for an unsearchable document */
        _customerRepository.Verify(repository => repository.FilterCustomersAsync(It.IsAny<CustomerFilters>(), It.IsAny<CancellationToken>()), Times.Never);
        _offerRepository.Verify(repository => repository.FilterOffersAsync(It.IsAny<OfferFilters>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact(DisplayName = "when no customer is identified, the simulation succeeds with a null customer and no customer lookup")]
    public async Task When_HandleAsync_IsCalled_WithoutCustomerIdentification_Then_NullCustomerIsReturned()
    {
        /* arrange: create an anonymous simulation request, its administrator and an eligible offer */
        var request = _fixture.Build<SimulationScheme>()
            .With(simulation => simulation.Document, (string?)null)
            .With(simulation => simulation.Phone, (string?)null)
            .With(simulation => simulation.Asset, Assets.Motorcycle)
            .With(simulation => simulation.CreditAmount, 30000m)
            .With(simulation => simulation.TermInMonths, (int?)null)
            .With(simulation => simulation.MaximumInstallment, (decimal?)null)
            .Create();

        var administrator = _fixture.Build<Administrator>()
            .With(entity => entity.Id, "administrator_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(entity => entity.Name, "Embracon")
            .With(entity => entity.IsDeleted, false)
            .Create();

        var offer = _fixture.Build<Offer>()
            .With(entity => entity.Id, "offer_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(entity => entity.AdministratorId, administrator.Id)
            .With(entity => entity.Asset, Assets.Motorcycle)
            .With(entity => entity.Bids, Bids.Free)
            .With(entity => entity.TermInMonths, 60)
            .With(entity => entity.AdministrationFeeRate, 15m)
            .With(entity => entity.AdvanceAdministrationFeeRate, 0m)
            .With(entity => entity.ReserveFundRate, 1m)
            .With(entity => entity.InsuranceRate, 0.5m)
            .With(entity => entity.CommissionRate, 3m)
            .With(entity => entity.IsActive, true)
            .With(entity => entity.IsDeleted, false)
            .Create();

        /* arrange: configure the offer and administrator repositories */
        _offerRepository.Setup(repository => repository.FilterOffersAsync(It.IsAny<OfferFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([offer]);

        _administratorRepository.Setup(repository => repository.FilterAdministratorsAsync(It.IsAny<AdministratorFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([administrator]);

        /* arrange: configure the simulation persistence inside a transaction */
        _simulationRepository.Setup(repository => repository.FilterSimulationsAsync(It.IsAny<SimulationFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        _simulationRepository.Setup(repository => repository.InsertAsync(It.IsAny<Simulation>(), It.IsAny<InsertionBehavior>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Simulation simulation, InsertionBehavior _, CancellationToken _) =>
            {
                simulation.Id = "simulation_d3TjZUiCvu32Uq2LiapbNWjKa";
                simulation.CreatedAt = DateTime.UtcNow;

                return simulation;
            });

        _unitOfWork.Setup(unit => unit.TransactionAsync(It.IsAny<CancellationToken>(), It.IsAny<Func<CancellationToken, Task<SimulationResultScheme>>>()))
            .Returns((CancellationToken token, Func<CancellationToken, Task<SimulationResultScheme>> action) => action(token));

        var handler = new SimulationHandler(_offerRepository.Object, _administratorRepository.Object, _customerRepository.Object, _simulationRepository.Object, _unitOfWork.Object, _mapper);

        /* act: handle the simulation request */
        var result = await handler.HandleAsync(request, TestContext.Current.CancellationToken);

        /* assert: verify the success result carries a null customer */
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data);
        Assert.Null(result.Data.CustomerId);
        Assert.Null(result.Data.CustomerName);

        /* assert: verify the offer is still simulated and no customer lookup happens */
        Assert.Single(result.Data.Offers);
        _customerRepository.Verify(repository => repository.FilterCustomersAsync(It.IsAny<CustomerFilters>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact(DisplayName = "when an offer administrator does not exist or is deleted, the offer is left out of the simulation")]
    public async Task When_HandleAsync_IsCalled_WithMissingAdministrator_Then_OfferIsLeftOut()
    {
        /* arrange: create the simulation request and the only existing administrator */
        var request = _fixture.Build<SimulationScheme>()
            .With(simulation => simulation.Document, (string?)null)
            .With(simulation => simulation.Phone, (string?)null)
            .With(simulation => simulation.Asset, Assets.RealEstate)
            .With(simulation => simulation.CreditAmount, 100000m)
            .With(simulation => simulation.TermInMonths, (int?)null)
            .With(simulation => simulation.MaximumInstallment, (decimal?)null)
            .Create();

        var administrator = _fixture.Build<Administrator>()
            .With(entity => entity.Id, "administrator_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(entity => entity.Name, "Embracon")
            .With(entity => entity.IsDeleted, false)
            .Create();

        /* arrange: create an offer of the existing administrator and one of a missing administrator */
        var offer = _fixture.Build<Offer>()
            .With(entity => entity.Id, "offer_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(entity => entity.AdministratorId, administrator.Id)
            .With(entity => entity.Asset, Assets.RealEstate)
            .With(entity => entity.Bids, Bids.Free)
            .With(entity => entity.TermInMonths, 80)
            .With(entity => entity.AdministrationFeeRate, 18.5m)
            .With(entity => entity.AdvanceAdministrationFeeRate, 2m)
            .With(entity => entity.ReserveFundRate, 1m)
            .With(entity => entity.InsuranceRate, 0.5m)
            .With(entity => entity.CommissionRate, 4m)
            .With(entity => entity.IsActive, true)
            .With(entity => entity.IsDeleted, false)
            .Create();

        var orphanOffer = _fixture.Build<Offer>()
            .With(entity => entity.Id, "offer_orphan")
            .With(entity => entity.AdministratorId, "administrator_missing")
            .With(entity => entity.Asset, Assets.RealEstate)
            .With(entity => entity.Bids, Bids.Free)
            .With(entity => entity.TermInMonths, 80)
            .With(entity => entity.AdministrationFeeRate, 1m)
            .With(entity => entity.AdvanceAdministrationFeeRate, 0m)
            .With(entity => entity.ReserveFundRate, 0m)
            .With(entity => entity.InsuranceRate, 0m)
            .With(entity => entity.CommissionRate, 0m)
            .With(entity => entity.IsActive, true)
            .With(entity => entity.IsDeleted, false)
            .Create();

        /* arrange: configure the repositories, with the orphan administrator absent from the not deleted ones */
        _offerRepository.Setup(repository => repository.FilterOffersAsync(It.IsAny<OfferFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([orphanOffer, offer]);

        _administratorRepository.Setup(repository => repository.FilterAdministratorsAsync(It.IsAny<AdministratorFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([administrator]);

        /* arrange: configure the simulation persistence inside a transaction */
        _simulationRepository.Setup(repository => repository.FilterSimulationsAsync(It.IsAny<SimulationFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        _simulationRepository.Setup(repository => repository.InsertAsync(It.IsAny<Simulation>(), It.IsAny<InsertionBehavior>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Simulation simulation, InsertionBehavior _, CancellationToken _) =>
            {
                simulation.Id = "simulation_d3TjZUiCvu32Uq2LiapbNWjKa";
                simulation.CreatedAt = DateTime.UtcNow;

                return simulation;
            });

        _unitOfWork.Setup(unit => unit.TransactionAsync(It.IsAny<CancellationToken>(), It.IsAny<Func<CancellationToken, Task<SimulationResultScheme>>>()))
            .Returns((CancellationToken token, Func<CancellationToken, Task<SimulationResultScheme>> action) => action(token));

        var handler = new SimulationHandler(_offerRepository.Object, _administratorRepository.Object, _customerRepository.Object, _simulationRepository.Object, _unitOfWork.Object, _mapper);

        /* act: handle the simulation request */
        var result = await handler.HandleAsync(request, TestContext.Current.CancellationToken);

        /* assert: verify only the offer of the existing administrator is simulated */
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data);

        var simulatedOffer = Assert.Single(result.Data.Offers);

        Assert.Equal(offer.Id, simulatedOffer.OfferId);
        Assert.Equal(administrator.Name, simulatedOffer.AdministratorName);
    }

    [Fact(DisplayName = "when no offer is eligible, an empty success result is returned")]
    public async Task When_HandleAsync_IsCalled_WithNoEligibleOffers_Then_EmptySuccessResultIsReturned()
    {
        /* arrange: create the simulation request */
        var request = _fixture.Build<SimulationScheme>()
            .With(simulation => simulation.Document, (string?)null)
            .With(simulation => simulation.Phone, (string?)null)
            .With(simulation => simulation.Asset, Assets.Services)
            .With(simulation => simulation.CreditAmount, 20000m)
            .With(simulation => simulation.TermInMonths, (int?)null)
            .With(simulation => simulation.MaximumInstallment, (decimal?)null)
            .Create();

        /* arrange: configure the repositories to return no offers and no administrators */
        _offerRepository.Setup(repository => repository.FilterOffersAsync(It.IsAny<OfferFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        _administratorRepository.Setup(repository => repository.FilterAdministratorsAsync(It.IsAny<AdministratorFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        /* arrange: configure the simulation persistence inside a transaction */
        _simulationRepository.Setup(repository => repository.FilterSimulationsAsync(It.IsAny<SimulationFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        _simulationRepository.Setup(repository => repository.InsertAsync(It.IsAny<Simulation>(), It.IsAny<InsertionBehavior>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Simulation simulation, InsertionBehavior _, CancellationToken _) =>
            {
                simulation.Id = "simulation_d3TjZUiCvu32Uq2LiapbNWjKa";
                simulation.CreatedAt = DateTime.UtcNow;

                return simulation;
            });

        _unitOfWork.Setup(unit => unit.TransactionAsync(It.IsAny<CancellationToken>(), It.IsAny<Func<CancellationToken, Task<SimulationResultScheme>>>()))
            .Returns((CancellationToken token, Func<CancellationToken, Task<SimulationResultScheme>> action) => action(token));

        var handler = new SimulationHandler(_offerRepository.Object, _administratorRepository.Object, _customerRepository.Object, _simulationRepository.Object, _unitOfWork.Object, _mapper);

        /* act: handle the simulation request */
        var result = await handler.HandleAsync(request, TestContext.Current.CancellationToken);

        /* assert: verify the empty success result */
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data);
        Assert.Empty(result.Data.Offers);
    }

    [Fact(DisplayName = "when the same simulation is handled twice, the result is identical and half cents round away from zero")]
    public async Task When_HandleAsync_IsCalled_TwiceWithSameInputs_Then_IdenticalResultIsReturned()
    {
        /* arrange: create the simulation request, its administrator and an offer landing on half cents */
        var request = _fixture.Build<SimulationScheme>()
            .With(simulation => simulation.Document, (string?)null)
            .With(simulation => simulation.Phone, (string?)null)
            .With(simulation => simulation.Asset, Assets.LightVehicle)
            .With(simulation => simulation.CreditAmount, 10000m)
            .With(simulation => simulation.TermInMonths, (int?)null)
            .With(simulation => simulation.MaximumInstallment, (decimal?)null)
            .Create();

        var administrator = _fixture.Build<Administrator>()
            .With(entity => entity.Id, "administrator_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(entity => entity.Name, "Embracon")
            .With(entity => entity.IsDeleted, false)
            .Create();

        var offer = _fixture.Build<Offer>()
            .With(entity => entity.Id, "offer_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(entity => entity.AdministratorId, administrator.Id)
            .With(entity => entity.Asset, Assets.LightVehicle)
            .With(entity => entity.Bids, Bids.Free)
            .With(entity => entity.TermInMonths, 8)
            .With(entity => entity.AdministrationFeeRate, 0.01m)
            .With(entity => entity.AdvanceAdministrationFeeRate, 0.00025m)
            .With(entity => entity.ReserveFundRate, 0m)
            .With(entity => entity.InsuranceRate, 0m)
            .With(entity => entity.CommissionRate, 0.00025m)
            .With(entity => entity.IsActive, true)
            .With(entity => entity.IsDeleted, false)
            .Create();

        /* arrange: configure the offer and administrator repositories */
        _offerRepository.Setup(repository => repository.FilterOffersAsync(It.IsAny<OfferFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([offer]);

        _administratorRepository.Setup(repository => repository.FilterAdministratorsAsync(It.IsAny<AdministratorFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([administrator]);

        /* arrange: configure the simulation persistence inside a transaction */
        _simulationRepository.Setup(repository => repository.FilterSimulationsAsync(It.IsAny<SimulationFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        _simulationRepository.Setup(repository => repository.InsertAsync(It.IsAny<Simulation>(), It.IsAny<InsertionBehavior>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Simulation simulation, InsertionBehavior _, CancellationToken _) =>
            {
                simulation.Id = "simulation_d3TjZUiCvu32Uq2LiapbNWjKa";
                simulation.CreatedAt = DateTime.UtcNow;

                return simulation;
            });

        _unitOfWork.Setup(unit => unit.TransactionAsync(It.IsAny<CancellationToken>(), It.IsAny<Func<CancellationToken, Task<SimulationResultScheme>>>()))
            .Returns((CancellationToken token, Func<CancellationToken, Task<SimulationResultScheme>> action) => action(token));

        var handler = new SimulationHandler(_offerRepository.Object, _administratorRepository.Object, _customerRepository.Object, _simulationRepository.Object, _unitOfWork.Object, _mapper);

        /* act: handle the same simulation request twice */
        var first = await handler.HandleAsync(request, TestContext.Current.CancellationToken);
        var second = await handler.HandleAsync(request, TestContext.Current.CancellationToken);

        /* assert: verify both runs succeed with a single simulatedOffer */
        Assert.True(first.IsSuccess);
        Assert.True(second.IsSuccess);
        Assert.NotNull(first.Data);
        Assert.NotNull(second.Data);

        var firstOffer = Assert.Single(first.Data.Offers);
        var secondOffer = Assert.Single(second.Data.Offers);

        /* assert: verify both runs produce the identical simulatedOffer */
        Assert.Equal(firstOffer, secondOffer);
        Assert.Equal(first.Data.CustomerId, second.Data.CustomerId);

        /* assert: verify half cents round away from zero in the installment composition */
        Assert.Equal(1250.00m, firstOffer.CommonFund);
        Assert.Equal(0.13m, firstOffer.AdministrationFee);
        Assert.Equal(1250.13m, firstOffer.Installment);
        Assert.Equal(10001.04m, firstOffer.TotalCost);

        /* assert: verify half cents round away from zero in the advance fee and the commission */
        Assert.Equal(0.03m, firstOffer.AdvanceAdministrationFee);
        Assert.Equal(0.03m, firstOffer.Commission);
    }

    [Fact(DisplayName = "when an identified customer simulates, the simulation is recorded with the quoted terms snapshot and no expiration")]
    public async Task When_HandleAsync_IsCalled_WithIdentifiedCustomer_Then_SimulationIsRecordedWithoutExpiration()
    {
        /* arrange: create the simulation request, the customer, the administrator and the eligible offer */
        var request = _fixture.Build<SimulationScheme>()
            .With(simulation => simulation.Document, "12345678909")
            .With(simulation => simulation.Phone, (string?)null)
            .With(simulation => simulation.Asset, Assets.RealEstate)
            .With(simulation => simulation.CreditAmount, 100000m)
            .With(simulation => simulation.TermInMonths, 80)
            .With(simulation => simulation.MaximumInstallment, 2000m)
            .Create();

        var customer = _fixture.Build<Customer>()
            .With(entity => entity.Id, "customer_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(entity => entity.Name, "Maria Silva")
            .With(entity => entity.Document, "12345678909")
            .With(entity => entity.IsDeleted, false)
            .Create();

        var administrator = _fixture.Build<Administrator>()
            .With(entity => entity.Id, "administrator_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(entity => entity.Name, "Embracon")
            .With(entity => entity.IsDeleted, false)
            .Create();

        var offer = _fixture.Build<Offer>()
            .With(entity => entity.Id, "offer_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(entity => entity.AdministratorId, administrator.Id)
            .With(entity => entity.Description, "free, fixed and embedded bids are accepted")
            .With(entity => entity.Asset, Assets.RealEstate)
            .With(entity => entity.Bids, Bids.Free | Bids.Fixed | Bids.Embedded)
            .With(entity => entity.TermInMonths, 80)
            .With(entity => entity.MinimumCreditAmount, 50000m)
            .With(entity => entity.MaximumCreditAmount, 500000m)
            .With(entity => entity.AdministrationFeeRate, 18.5m)
            .With(entity => entity.AdvanceAdministrationFeeRate, 2m)
            .With(entity => entity.ReserveFundRate, 1m)
            .With(entity => entity.InsuranceRate, 0.5m)
            .With(entity => entity.CommissionRate, 4m)
            .With(entity => entity.IsActive, true)
            .With(entity => entity.IsDeleted, false)
            .Create();

        /* arrange: configure the repositories and capture the recorded simulation */
        var recorded = default(Simulation);

        _customerRepository.Setup(repository => repository.FilterCustomersAsync(It.IsAny<CustomerFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([customer]);

        _offerRepository.Setup(repository => repository.FilterOffersAsync(It.IsAny<OfferFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([offer]);

        _administratorRepository.Setup(repository => repository.FilterAdministratorsAsync(It.IsAny<AdministratorFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([administrator]);

        _simulationRepository.Setup(repository => repository.FilterSimulationsAsync(It.IsAny<SimulationFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        _simulationRepository.Setup(repository => repository.InsertAsync(It.IsAny<Simulation>(), It.IsAny<InsertionBehavior>(), It.IsAny<CancellationToken>()))
            .Callback((Simulation simulation, InsertionBehavior _, CancellationToken _) => recorded = simulation)
            .ReturnsAsync((Simulation simulation, InsertionBehavior _, CancellationToken _) =>
            {
                simulation.Id = "simulation_d3TjZUiCvu32Uq2LiapbNWjKa";
                simulation.CreatedAt = DateTime.UtcNow;

                return simulation;
            });

        _unitOfWork.Setup(unit => unit.TransactionAsync(It.IsAny<CancellationToken>(), It.IsAny<Func<CancellationToken, Task<SimulationResultScheme>>>()))
            .Returns((CancellationToken token, Func<CancellationToken, Task<SimulationResultScheme>> action) => action(token));

        var handler = new SimulationHandler(_offerRepository.Object, _administratorRepository.Object, _customerRepository.Object, _simulationRepository.Object, _unitOfWork.Object, _mapper);

        /* act: handle the simulation request */
        var result = await handler.HandleAsync(request, TestContext.Current.CancellationToken);

        /* assert: verify the recorded simulation carries the customer and the informed criteria */
        Assert.True(result.IsSuccess);
        Assert.NotNull(recorded);
        Assert.Equal(customer.Id, recorded.CustomerId);
        Assert.Equal(customer.Name, recorded.CustomerName);

        Assert.Equal(Assets.RealEstate, recorded.Asset);
        Assert.Equal(100000m, recorded.CreditAmount);
        Assert.Equal(80, recorded.TermInMonths);
        Assert.Equal(2000m, recorded.MaximumInstallment);

        /* assert: verify an identified customer simulation never expires */
        Assert.Null(recorded.ExpiresAt);
        Assert.Null(result.Data!.ExpiresAt);

        /* assert: verify the snapshot keeps the quoted rates and amounts */
        var snapshot = Assert.Single(recorded.Offers);

        Assert.Equal(0, snapshot.Position);
        Assert.Equal(offer.Id, snapshot.OfferId);
        Assert.Equal(administrator.Name, snapshot.AdministratorName);
        Assert.Equal(18.5m, snapshot.AdministrationFeeRate);
        Assert.Equal(4m, snapshot.CommissionRate);
        Assert.Equal(1500.00m, snapshot.Installment);
        Assert.Equal(120000.00m, snapshot.TotalCost);

        /* assert: verify the result identifies the recorded simulation */
        Assert.Equal("simulation_d3TjZUiCvu32Uq2LiapbNWjKa", result.Data.Id);
        Assert.Equal(80, result.Data.TermInMonths);
        Assert.Equal(2000m, result.Data.MaximumInstallment);
    }

    [Fact(DisplayName = "when no customer is identified, the anonymous simulation is recorded with the retention expiration")]
    public async Task When_HandleAsync_IsCalled_WithoutCustomer_Then_AnonymousSimulationExpiresAfterRetention()
    {
        /* arrange: create an anonymous simulation request with no eligible offer */
        var request = _fixture.Build<SimulationScheme>()
            .With(simulation => simulation.Document, (string?)null)
            .With(simulation => simulation.Phone, (string?)null)
            .With(simulation => simulation.Asset, Assets.LightVehicle)
            .With(simulation => simulation.CreditAmount, 80000m)
            .With(simulation => simulation.TermInMonths, (int?)null)
            .With(simulation => simulation.MaximumInstallment, (decimal?)null)
            .Create();

        /* arrange: configure the repositories and capture the recorded simulation */
        var recorded = default(Simulation);
        var before = DateTime.UtcNow;

        _offerRepository.Setup(repository => repository.FilterOffersAsync(It.IsAny<OfferFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        _administratorRepository.Setup(repository => repository.FilterAdministratorsAsync(It.IsAny<AdministratorFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        _simulationRepository.Setup(repository => repository.FilterSimulationsAsync(It.IsAny<SimulationFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        _simulationRepository.Setup(repository => repository.InsertAsync(It.IsAny<Simulation>(), It.IsAny<InsertionBehavior>(), It.IsAny<CancellationToken>()))
            .Callback((Simulation simulation, InsertionBehavior _, CancellationToken _) => recorded = simulation)
            .ReturnsAsync((Simulation simulation, InsertionBehavior _, CancellationToken _) =>
            {
                simulation.Id = "simulation_d3TjZUiCvu32Uq2LiapbNWjKa";
                simulation.CreatedAt = DateTime.UtcNow;

                return simulation;
            });

        _unitOfWork.Setup(unit => unit.TransactionAsync(It.IsAny<CancellationToken>(), It.IsAny<Func<CancellationToken, Task<SimulationResultScheme>>>()))
            .Returns((CancellationToken token, Func<CancellationToken, Task<SimulationResultScheme>> action) => action(token));

        var handler = new SimulationHandler(_offerRepository.Object, _administratorRepository.Object, _customerRepository.Object, _simulationRepository.Object, _unitOfWork.Object, _mapper);

        /* act: handle the anonymous simulation request */
        var result = await handler.HandleAsync(request, TestContext.Current.CancellationToken);

        /* assert: verify the anonymous simulation is recorded without a customer */
        Assert.True(result.IsSuccess);
        Assert.NotNull(recorded);
        Assert.Null(recorded.CustomerId);
        Assert.Null(recorded.CustomerName);
        Assert.Empty(recorded.Offers);

        /* assert: verify the expiration follows the anonymous retention */
        Assert.NotNull(recorded.ExpiresAt);
        Assert.InRange(recorded.ExpiresAt.Value, before.AddDays(Simulation.AnonymousRetentionInDays), DateTime.UtcNow.AddDays(Simulation.AnonymousRetentionInDays));
        Assert.Equal(recorded.ExpiresAt, result.Data!.ExpiresAt);
    }

    [Fact(DisplayName = "when expired anonymous simulations exist, they are cleaned up while the new simulation is recorded")]
    public async Task When_HandleAsync_IsCalled_WithExpiredSimulations_Then_ExpiredSimulationsAreDeleted()
    {
        /* arrange: create an anonymous simulation request and an expired recorded simulation */
        var request = _fixture.Build<SimulationScheme>()
            .With(simulation => simulation.Document, (string?)null)
            .With(simulation => simulation.Phone, (string?)null)
            .With(simulation => simulation.Asset, Assets.RealEstate)
            .With(simulation => simulation.CreditAmount, 100000m)
            .With(simulation => simulation.TermInMonths, (int?)null)
            .With(simulation => simulation.MaximumInstallment, (decimal?)null)
            .Create();

        var expired = _fixture.Build<Simulation>()
            .With(entity => entity.Id, "simulation_expired")
            .With(entity => entity.CustomerId, (string?)null)
            .With(entity => entity.CustomerName, (string?)null)
            .With(entity => entity.ExpiresAt, DateTime.UtcNow.AddDays(-1))
            .With(entity => entity.Offers, [])
            .With(entity => entity.IsDeleted, false)
            .Create();

        /* arrange: configure the repositories and capture the cleanup filters */
        var expiredFilters = default(SimulationFilters);

        _offerRepository.Setup(repository => repository.FilterOffersAsync(It.IsAny<OfferFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        _administratorRepository.Setup(repository => repository.FilterAdministratorsAsync(It.IsAny<AdministratorFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        _simulationRepository.Setup(repository => repository.FilterSimulationsAsync(It.IsAny<SimulationFilters>(), It.IsAny<CancellationToken>()))
            .Callback((SimulationFilters filters, CancellationToken _) => expiredFilters = filters)
            .ReturnsAsync([expired]);

        _simulationRepository.Setup(repository => repository.DeleteAsync(expired, DeletionBehavior.Hard, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        _simulationRepository.Setup(repository => repository.InsertAsync(It.IsAny<Simulation>(), It.IsAny<InsertionBehavior>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Simulation simulation, InsertionBehavior _, CancellationToken _) =>
            {
                simulation.Id = "simulation_d3TjZUiCvu32Uq2LiapbNWjKa";
                simulation.CreatedAt = DateTime.UtcNow;

                return simulation;
            });

        _unitOfWork.Setup(unit => unit.TransactionAsync(It.IsAny<CancellationToken>(), It.IsAny<Func<CancellationToken, Task<SimulationResultScheme>>>()))
            .Returns((CancellationToken token, Func<CancellationToken, Task<SimulationResultScheme>> action) => action(token));

        var handler = new SimulationHandler(_offerRepository.Object, _administratorRepository.Object, _customerRepository.Object, _simulationRepository.Object, _unitOfWork.Object, _mapper);

        /* act: handle the simulation request */
        var result = await handler.HandleAsync(request, TestContext.Current.CancellationToken);

        /* assert: verify the cleanup only targets expired simulations */
        Assert.True(result.IsSuccess);
        Assert.NotNull(expiredFilters);
        Assert.Equal(true, expiredFilters.IsExpired);
        Assert.Equal(false, expiredFilters.IsDeleted);

        /* assert: verify the expired simulation is hard deleted inside the transaction */
        _simulationRepository.Verify(repository => repository.DeleteAsync(expired, DeletionBehavior.Hard, It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWork.Verify(unit => unit.TransactionAsync(It.IsAny<CancellationToken>(), It.IsAny<Func<CancellationToken, Task<SimulationResultScheme>>>()), Times.Once);
    }
}
