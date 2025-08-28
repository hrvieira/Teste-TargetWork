namespace Cadastro.Domain.Entities
{
    public class Product : BaseModel
    {
        public string Name { get; set; }
        public decimal Value { get; set; }

        public bool Available { get; set; }
        
        public int ClientId { get; set; } 
        public virtual Client Client { get; set; }
    }
}