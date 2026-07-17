namespace Bibliotek.services
{
    public class ImageService
    {
       
            public async Task<string> SaveImage(IFormFile image)
            {
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(image.FileName);

                var path = Path.Combine("wwwroot/Images/Book", fileName);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    await image.CopyToAsync(stream);
                }

                return fileName;
            }

            public void DeleteImage(string fileName)
            {
                if (string.IsNullOrEmpty(fileName))
                    return;

                var path = Path.Combine("wwwroot/Images/Book", fileName);

                if (File.Exists(path))
                {
                    File.Delete(path);
                }
            }
        }
    }
