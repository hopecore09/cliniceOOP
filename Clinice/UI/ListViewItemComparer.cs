using System.Collections;

public class ListViewItemComparer : IComparer
{
    private int _columnIndex;
    private bool _sortAscending;

    public ListViewItemComparer(int columnIndex, bool sortAscending)
    {
        _columnIndex = columnIndex;
        _sortAscending = sortAscending;
    }

    public int Compare(object x, object y)
    {
        ListViewItem itemX = x as ListViewItem;
        ListViewItem itemY = y as ListViewItem;

        if (_columnIndex == 1) 
        {
            DateTime dateX, dateY;
            bool validDateX = DateTime.TryParse(itemX.SubItems[_columnIndex].Text, out dateX);
            bool validDateY = DateTime.TryParse(itemY.SubItems[_columnIndex].Text, out dateY);

            if (validDateX && validDateY)
            {
                int compareResult = DateTime.Compare(dateX, dateY);
                return _sortAscending ? compareResult : -compareResult;
            }
            else
            {
                int compareResult = string.Compare(itemX.SubItems[_columnIndex].Text, itemY.SubItems[_columnIndex].Text);
                return _sortAscending ? compareResult : -compareResult;
            }
        }
        else
        {
            int compareResult = string.Compare(itemX.SubItems[_columnIndex].Text, itemY.SubItems[_columnIndex].Text);
            return _sortAscending ? compareResult : -compareResult;
        }
    }
}
