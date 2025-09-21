using BusinessLayer.Utils;

namespace BusinessLayer.DTOs;

public abstract class PageableRequest
{
    private int _itemsPerPage = Constants.DefaultItemsPerPage;
    public int ItemsPerPage
    {
        get => _itemsPerPage;
        set => _itemsPerPage = int.Min(value, Constants.MaxItemsPerPage);
    }

    private int _page = 1;
    public int Page
    {
        get => _page;
        set => _page = int.Max(value, 1);
    }
}
