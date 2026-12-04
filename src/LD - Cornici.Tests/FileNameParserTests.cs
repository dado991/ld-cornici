using Xunit;

namespace LDCornici.Tests
{
    public class FileNameParserTests
    {
        private const string Tipico = @"C:\Foto\Milan\Rossi_Milan_12-03-2012_62_150.jpg";

        [Fact]
        public void NomeFileTipico_RestituisceTuttiICampi()
        {
            Assert.Equal("Rossi", FileNameParser.Nome(Tipico));
            Assert.Equal("Milan", FileNameParser.Squadra(Tipico));
            Assert.Equal("12-03-2012", FileNameParser.DataNascita(Tipico));
            Assert.Equal("62", FileNameParser.Peso(Tipico));
            Assert.Equal("150", FileNameParser.Altezza(Tipico));
        }

        // Regressione: la versione 1.9.0 divideva il percorso intero, quindi un "_"
        // nel nome di una cartella spostava tutti i campi.
        [Theory]
        [InlineData(@"C:\Foto_2026\Squadra_A\Rossi_Milan_12-03-2012_62_150.jpg")]
        [InlineData(@"C:\_Foto\Rossi_Milan_12-03-2012_62_150.jpg")]
        [InlineData("/home/utente/foto_2026/Rossi_Milan_12-03-2012_62_150.jpg")]
        [InlineData(@"\\server\condivisa_foto\Rossi_Milan_12-03-2012_62_150.jpg")]
        public void UnderscoreNelleCartelle_NonSpostaICampi(string path)
        {
            Assert.Equal("Rossi", FileNameParser.Nome(path));
            Assert.Equal("Milan", FileNameParser.Squadra(path));
            Assert.Equal("12-03-2012", FileNameParser.DataNascita(path));
            Assert.Equal("62", FileNameParser.Peso(path));
            Assert.Equal("150", FileNameParser.Altezza(path));
        }

        [Theory]
        [InlineData("Rossi_Milan_12-03-2012_62_150.jpg")]
        [InlineData("/foto/Rossi_Milan_12-03-2012_62_150.jpg")]
        [InlineData(@"C:\foto\Rossi_Milan_12-03-2012_62_150.jpg")]
        public void SeparatoriDiversi_DannoLoStessoRisultato(string path)
        {
            Assert.Equal("Rossi", FileNameParser.Nome(path));
            Assert.Equal("150", FileNameParser.Altezza(path));
        }

        [Fact]
        public void AltezzaConDecimali_MantieneIDecimali()
        {
            Assert.Equal("150.5", FileNameParser.Altezza("Rossi_Milan_12-03-2012_62_150.5.jpg"));
        }

        [Fact]
        public void DataConPunti_MantieneIPunti()
        {
            Assert.Equal("12.03.2012", FileNameParser.DataNascita("Rossi_Milan_12.03.2012_62_150.jpg"));
        }

        [Fact]
        public void AltezzaSenzaEstensione_RestituisceIlValore()
        {
            Assert.Equal("150", FileNameParser.Altezza("Rossi_Milan_12-03-2012_62_150"));
        }

        [Fact]
        public void PiuCampiDelPrevisto_UsaIPrimiCinque()
        {
            string path = "Rossi_Milan_12-03-2012_62_150_extra.jpg";
            Assert.Equal("Rossi", FileNameParser.Nome(path));
            Assert.Equal("150", FileNameParser.Altezza(path));
        }

        [Fact]
        public void NomeVuoto_SeIlFileIniziaConUnderscore()
        {
            Assert.Equal(string.Empty, FileNameParser.Nome("_Milan_12-03-2012_62_150.jpg"));
        }

        [Fact]
        public void SpaziAIniziEFine_VengonoTolti()
        {
            string path = " Rossi Mario _ Milan _12-03-2012_62_150 .jpg";
            Assert.Equal("Rossi Mario", FileNameParser.Nome(path));
            Assert.Equal("Milan", FileNameParser.Squadra(path));
            Assert.Equal("150", FileNameParser.Altezza(path));
            Assert.Equal("TIZIO CAIO", FileNameParser.Nome(" TIZIO CAIO .jpg"));
        }
        [Fact]
        public void NomeSenzaUnderscore_UsaIlNomeDelFileComeNome()
        {
            Assert.Equal("TIZIO CAIO", FileNameParser.Nome(@"C:\giocatori\TIZIO CAIO.jpg"));
            Assert.Equal(FileNameParser.FormatError, FileNameParser.Squadra("TIZIO CAIO.jpg"));
        }
        [Theory]
        [InlineData("Rossi.jpg")]
        [InlineData("")]
        [InlineData(null)]
        public void NomeSenzaUnderscore_StatisticheInErrore(string path)
        {
            if (string.IsNullOrEmpty(path))
                Assert.Equal(FileNameParser.FormatError, FileNameParser.Nome(path));
            Assert.Equal(FileNameParser.FormatError, FileNameParser.Squadra(path));
            Assert.Equal(FileNameParser.FormatError, FileNameParser.Altezza(path));
        }

        [Theory]
        [InlineData("Rossi_Milan.jpg")]
        [InlineData("Rossi_Milan_12-03-2012.jpg")]
        [InlineData("Rossi_Milan_12-03-2012_62.jpg")]
        public void CampiMancanti_SegnalaErroreSoloPerQuelliAssenti(string path)
        {
            Assert.Equal("Rossi", FileNameParser.Nome(path));
            Assert.Equal("Milan", FileNameParser.Squadra(path));
            Assert.Equal(FileNameParser.FormatError, FileNameParser.Altezza(path));
        }
    }
}
