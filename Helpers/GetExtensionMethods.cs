namespace EduKate.Helpers
{
    public static class GetExtensionMethods
    {
        public static bool CheckSize(this IFormFile file, int mb)
        {
            return file.Length < 1024 * 1024 * mb;
        }
        public static bool CheckType(this IFormFile file, string type)
        {
            return file.ContentType.Contains(type);
        }

        public static string SaveFile(this IFormFile file, string folderPath)
        {
            string imagePath = Guid.NewGuid() + file.FileName;
            string path = Path.Combine(folderPath, imagePath);
            using FileStream stream = new(path, FileMode.Create);
            file.CopyToAsync(stream);
            return imagePath;
        }

    }
}
