using LAE_MMV.Models;
using Newtonsoft.Json;
using System.IO;
using System.Threading.Tasks;
using System.Xml;

namespace LAE_MMV.Services.Data
{
    public class MineDataService : IMineDataService
    {
        public async Task<MineModel> LoadModelAsync(string filePath)
        {
            try
            {
                using (var stream = new FileStream(filePath, FileMode.Open))
                using (var reader = new StreamReader(stream))
                {
                    var json = await reader.ReadToEndAsync();
                    return JsonConvert.DeserializeObject<MineModel>(json);
                }
            }
            catch (Exception ex)
            {
                throw new MineDataException("Ошибка загрузки модели", ex);
            }
        }

        public async Task SaveModelAsync(MineModel model, string filePath)
        {
            try
            {
                var json = JsonConvert.SerializeObject(model, Formatting.Indented);
                await File.WriteAllTextAsync(filePath, json);
            }
            catch (Exception ex)
            {
                throw new MineDataException("Ошибка сохранения модели", ex);
            }
        }
    }
}