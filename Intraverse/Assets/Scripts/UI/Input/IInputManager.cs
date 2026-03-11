namespace Dreamtime.inputs
{
    public interface IInputManager
    {
        bool GetCopyInputDown();

        bool GetPasteInputDown();

        bool GetDuplicateInputDown();

        bool GetExtractSubGraphInputDown();

        bool GetDeleteInputDown();

        bool GetSelectAllInputDown();
    }
}
