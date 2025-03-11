namespace DataModels.IOModels
{
    public class ResponseModel
    {
        public object Data { get; set; } = new object();
        public string Message { get; set; } = string.Empty;
        public bool Status { get; set; }
    }
}