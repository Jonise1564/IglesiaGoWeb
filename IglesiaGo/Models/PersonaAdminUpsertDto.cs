public class PersonaAdminUpsertDto
    {
        public string DocumentoIdentidad { get; set; } = string.Empty;
        public string Nombres { get; set; } = string.Empty;
        public string Apellidos { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Telefono { get; set; }
        public string? TelefonoAlternativo { get; set; }
        public DateTime? FechaNacimiento { get; set; }
        public string? Genero { get; set; }
        public string? EstadoCivil { get; set; }
        public string? Direccion { get; set; }
        public string? Ciudad { get; set; }
        public string? EstadoProvincia { get; set; }
        public string? CodigoPostal { get; set; }
        public string? Pais { get; set; }
        public string TipoPersona { get; set; } = "Miembro";
        public int? UsuarioId { get; set; }
        public string? EmailAcceso { get; set; }
        public string? Password { get; set; }
    }