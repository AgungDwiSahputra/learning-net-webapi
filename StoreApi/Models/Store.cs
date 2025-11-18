using System.ComponentModel.DataAnnotations;

namespace StoreApi.Models
{
    /// <summary>
    /// Represents a store entity. Contains basic information and geographic coordinates.
    /// </summary>
    public class Store
    {
        /// <summary>
        /// Primary key for the store.
        /// </summary>
        [Key]
        public int Id { get; set; }

        /// <summary>
        /// Name of the store.
        /// </summary>
        [Required]
        public string NamaToko { get; set; } = string.Empty;

        /// <summary>
        /// Address of the store.
        /// </summary>
        [Required]
        public string AlamatToko { get; set; } = string.Empty;

        /// <summary>
        /// Additional description of the store.
        /// </summary>
        public string? Keterangan { get; set; }
        
        /// <summary>
        /// Latitude coordinate of the store's location.
        /// </summary>
        public double Latitude { get; set; }

        /// <summary>
        /// Longitude coordinate of the store's location.
        /// </summary>
        public double Longitude { get; set; }

        /// <summary>
        /// The date and time when the store record was created.
        /// </summary>
        public DateTime CreateDate { get; set; }
    }
}