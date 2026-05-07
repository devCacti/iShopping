namespace iShopping.Forms.Base
{
    public interface ICrudForm<T>
    {
        Button NewButton { get; }

        Button SaveButton { get; }

        Button EditButton { get; }

        Button DeleteButton { get; }

        DataGridView DataGridView { get; }

        T BuildEntity();

        void ApplyFields(T item);

        void PopulateFields(T item);

        bool ValidateInput();

        void ClearFields();
    }
}