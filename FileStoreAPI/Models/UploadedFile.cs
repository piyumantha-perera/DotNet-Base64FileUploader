namespace FileStoreAPI.Models
{
    public class UploadedFile
    {
        public int Id { get; set; }
        public string FileName { get; set; }
        public string ContentType { get; set; }
        public string FileBase64 { get; set; }
        public DateTime UploadedDate { get; set; }
    }

}
