namespace Apta.Application.Handlers.Proposals;

public sealed class ProposalCreationHandler(IProposalRepository repository, ICustomerRepository customerRepository, IOfferRepository offerRepository, IAdministratorRepository administratorRepository, IUnitOfWork unitOfWork, IMapper mapper) :
    IDispatchHandler<ProposalCreationScheme, Result<ProposalScheme>>
{
    public async Task<Result<ProposalScheme>> HandleAsync(ProposalCreationScheme parameters, CancellationToken cancellation = default)
    {
        var customerFilters = CustomerFilters.AsBuilder()
            .WithIdentifier(parameters.CustomerId)
            .WithIsDeleted(false)
            .Build();

        var customers = await customerRepository.FilterCustomersAsync(customerFilters, cancellation);
        var customer = customers.FirstOrDefault();

        if (customer is null)
        {
            return Result<ProposalScheme>.Failure(CustomerErrors.DoesNotExist);
        }

        var offerFilters = OfferFilters.AsBuilder()
            .WithIdentifier(parameters.OfferId)
            .WithIsActive(true)
            .WithIsDeleted(false)
            .Build();

        var offers = await offerRepository.FilterOffersAsync(offerFilters, cancellation);
        var offer = offers.FirstOrDefault();

        if (offer is null)
        {
            return Result<ProposalScheme>.Failure(OfferErrors.DoesNotExist);
        }

        if (parameters.CreditAmount < offer.MinimumCreditAmount || parameters.CreditAmount > offer.MaximumCreditAmount)
        {
            return Result<ProposalScheme>.Failure(ProposalErrors.CreditAmountOutsideOfferRange);
        }

        var administratorFilters = AdministratorFilters.AsBuilder()
            .WithIdentifier(offer.AdministratorId)
            .WithIsDeleted(false)
            .Build();

        var administrators = await administratorRepository.FilterAdministratorsAsync(administratorFilters, cancellation);
        var administrator = administrators.FirstOrDefault();

        if (administrator is null)
        {
            return Result<ProposalScheme>.Failure(AdministratorErrors.DoesNotExist);
        }

        var proposal = mapper.Map<Proposal>((customer, administrator, offer, parameters.CreditAmount));

        proposal.Installment = proposal.CommonFund + proposal.AdministrationFee + proposal.ReserveFund + proposal.Insurance;
        proposal.TotalCost = proposal.Installment * proposal.TermInMonths;

        var details = await unitOfWork.TransactionAsync(cancellation, async cancellationToken =>
        {
            var persistedProposal = await repository.InsertAsync(proposal, cancellation: cancellationToken);

            return mapper.Map<ProposalScheme>(persistedProposal);
        });

        return Result<ProposalScheme>.Success(details);
    }
}
