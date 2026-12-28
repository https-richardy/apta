namespace Apta.Application.Handlers.Proposals;

public sealed class ProposalCustomerViewHandler(IProposalRepository repository, IMapper mapper) :
    IDispatchHandler<ProposalCustomerViewParameters, Result<ProposalCustomerViewScheme>>
{
    public async Task<Result<ProposalCustomerViewScheme>> HandleAsync(ProposalCustomerViewParameters parameters, CancellationToken cancellation = default)
    {
        var filters = ProposalFilters.AsBuilder()
            .WithIdentifier(parameters.Id)
            .WithIsDeleted(false)
            .Build();

        var proposals = await repository.FilterProposalsAsync(filters, cancellation);
        var proposal = proposals.FirstOrDefault();

        if (proposal is null)
        {
            return Result<ProposalCustomerViewScheme>.Failure(ProposalErrors.DoesNotExist);
        }

        var result = mapper.Map<ProposalCustomerViewScheme>(proposal);

        return Result<ProposalCustomerViewScheme>.Success(result);
    }
}
