namespace iShopping.Forms.Base
{
    public interface ICrudForm<T>
    {
        Button NewButton { get; }

        Button SaveButton { get; }

        Button EditButton { get; }

        Button DeleteButton { get; }

        DataGridView DataGridView { get; }

        Task AddAsync();

        Task UpdateAsync(T item);

        Task DeleteAsync(T item);

        Task RefreshAsync();

        void PopulateFields(T item);

        void ClearFields();
    }
}