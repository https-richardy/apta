namespace Apta.WebUI.Tests.Unit.Components;

public sealed class PaginationControlsTests : BunitContext
{
    public PaginationControlsTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddFluentUIComponents();
    }

    [Fact(DisplayName = "[component] - when rendered in the middle of the pages, the current page, the total of pages and the total of records are shown")]
    public void When_RenderedInTheMiddle_Then_PageInformationIsShown()
    {
        /* act: render the controls on the second of three pages */
        var content = Render<PaginationControls>(parameters => parameters
            .Add(component => component.PageNumber, 2)
            .Add(component => component.PageSize, 10)
            .Add(component => component.Total, 25)
            .Add(component => component.TotalPages, 3)
            .Add(component => component.HasPreviousPage, true)
            .Add(component => component.HasNextPage, true));

        /* assert: the operator sees where he is and how much there is */
        Assert.Contains("Página 2 de 3", content.Markup);
        Assert.Contains("25 registros", content.Markup);
        Assert.Contains("Anterior", content.Markup);
        Assert.Contains("Próxima", content.Markup);
    }

    [Fact(DisplayName = "[component] - when the next and previous actions are clicked, the adjacent pages are requested")]
    public void When_NextAndPreviousClicked_Then_AdjacentPagesAreRequested()
    {
        /* arrange: capture the requested pages */
        var requested = new List<int>();

        var content = Render<PaginationControls>(parameters => parameters
            .Add(component => component.PageNumber, 2)
            .Add(component => component.PageSize, 10)
            .Add(component => component.Total, 25)
            .Add(component => component.TotalPages, 3)
            .Add(component => component.HasPreviousPage, true)
            .Add(component => component.HasNextPage, true)
            .Add(component => component.OnPageChanged, page => requested.Add(page)));

        /* act: click previous and then next */
        var buttons = content.FindAll("fluent-button");

        buttons[0].Click();
        buttons[1].Click();

        /* assert: the adjacent pages were requested in order */
        Assert.Equal([1, 3], requested);
    }

    [Fact(DisplayName = "[component] - when on the first page, the previous action is disabled and when on the last page, the next action is disabled")]
    public void When_OnTheEdges_Then_TheUnavailableActionIsDisabled()
    {
        /* act: render on the first page and then on the last page */
        var first = Render<PaginationControls>(parameters => parameters
            .Add(component => component.PageNumber, 1)
            .Add(component => component.PageSize, 10)
            .Add(component => component.Total, 25)
            .Add(component => component.TotalPages, 3)
            .Add(component => component.HasNextPage, true));

        var last = Render<PaginationControls>(parameters => parameters
            .Add(component => component.PageNumber, 3)
            .Add(component => component.PageSize, 10)
            .Add(component => component.Total, 25)
            .Add(component => component.TotalPages, 3)
            .Add(component => component.HasPreviousPage, true));

        /* assert: only the unavailable direction is disabled on each edge */
        Assert.NotNull(first.FindAll("fluent-button")[0].GetAttribute("disabled"));
        Assert.Null(first.FindAll("fluent-button")[1].GetAttribute("disabled"));

        Assert.Null(last.FindAll("fluent-button")[0].GetAttribute("disabled"));
        Assert.NotNull(last.FindAll("fluent-button")[1].GetAttribute("disabled"));
    }

    [Fact(DisplayName = "[component] - when the page size is changed, each new size is requested exactly once and the current size is ignored")]
    public async Task When_PageSizeChanged_Then_EachNewSizeIsRequestedExactlyOnce()
    {
        /* arrange: capture every requested size */
        var requested = new List<int>();

        var content = Render<PaginationControls>(parameters => parameters
            .Add(component => component.PageNumber, 1)
            .Add(component => component.PageSize, 10)
            .Add(component => component.Total, 25)
            .Add(component => component.TotalPages, 3)
            .Add(component => component.HasNextPage, true)
            .Add(component => component.OnPageSizeChanged, size => requested.Add(size)));

        /* act: choose every size in sequence in the select, including the current one */
        var select = content.FindComponent<FluentSelect<int, int>>();

        await content.InvokeAsync(() => select.Instance.ValueChanged.InvokeAsync(25));
        await content.InvokeAsync(() => select.Instance.ValueChanged.InvokeAsync(50));
        await content.InvokeAsync(() => select.Instance.ValueChanged.InvokeAsync(100));
        await content.InvokeAsync(() => select.Instance.ValueChanged.InvokeAsync(10));

        /* assert: each change fired a single request, with no repeated invocation looping back */
        Assert.Equal([25, 50, 100], requested);
    }

    [Fact(DisplayName = "[component] - when there are no records, a single empty page is shown with both actions disabled")]
    public void When_ThereAreNoRecords_Then_SingleEmptyPageIsShown()
    {
        /* act: render the controls with no records */
        var content = Render<PaginationControls>(parameters => parameters
            .Add(component => component.PageNumber, 1)
            .Add(component => component.PageSize, 10)
            .Add(component => component.Total, 0)
            .Add(component => component.TotalPages, 1));

        /* assert: the empty state reads as one page with nothing to navigate */
        Assert.Contains("Página 1 de 1", content.Markup);
        Assert.Contains("0 registros", content.Markup);

        Assert.NotNull(content.FindAll("fluent-button")[0].GetAttribute("disabled"));
        Assert.NotNull(content.FindAll("fluent-button")[1].GetAttribute("disabled"));
    }

    [Fact(DisplayName = "[component] - when rendered, the page size select reserves its real width and carries its label so the controls fit on a single line inside a sheet without overlapping or wrapping")]
    public void When_Rendered_Then_PageSizeSelectReservesItsRealWidth()
    {
        /* act: render the controls */
        var content = Render<PaginationControls>(parameters => parameters
            .Add(component => component.PageNumber, 1)
            .Add(component => component.PageSize, 10)
            .Add(component => component.Total, 12)
            .Add(component => component.TotalPages, 2)
            .Add(component => component.HasNextPage, true));

        /* assert: the select reserves the width it really renders at, its label travels inside it, and every control stays visible on the same line */
        Assert.Contains("180px", content.Markup);
        Assert.Contains("10 por página", content.Markup);
        Assert.DoesNotContain("fluent-menu", content.Markup);
        Assert.Contains("Anterior", content.Markup);
        Assert.Contains("Próxima", content.Markup);
    }

    [Fact(DisplayName = "[component] - when there is a single record, the record count is written in the singular")]
    public void When_ThereIsASingleRecord_Then_CountIsSingular()
    {
        /* act: render the controls with a single record */
        var content = Render<PaginationControls>(parameters => parameters
            .Add(component => component.PageNumber, 1)
            .Add(component => component.PageSize, 10)
            .Add(component => component.Total, 1)
            .Add(component => component.TotalPages, 1));

        /* assert: the count uses the singular form */
        Assert.Contains("1 registro", content.Markup);
        Assert.DoesNotContain("1 registros", content.Markup);
    }
}
