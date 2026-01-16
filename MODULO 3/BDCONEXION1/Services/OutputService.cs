// <summary>
// Implementation of oputput styling services.

class OutputService : IOutputService
{
    // Method of output styling services.

    #region Methods
    // <inheritdoc/>
    // Styles the output by printing a decorative line

    public void StyleOutput()
    {
        Console.WriteLine("######################################");
    }

    #endregion
}