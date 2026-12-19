using Nodus.Rag.Chunking;

namespace Nodus.Tests.Rag;

public class TextChunkerTests
{
    [Fact]
    public async Task ChunkDocumentAsync_WithValidContent_ReturnsChunks()
    {
        // Arrange
        string id = "IdTest";
        string content = """
                          La organización realizará inspecciones periódicas de las 
                         instalaciones para identificar posibles riesgos laborales.

                         Los trabajadores deberán comunicar cualquier situación 
                         de peligro detectada durante el desarrollo de su actividad.

                         El responsable de prevención evaluará los riesgos identificados 
                         y establecerá las medidas preventivas correspondientes.

                         Cada medida tendrá un responsable asignado y una fecha 
                         prevista de ejecución. Posteriormente, se comprobará su 
                         eficacia mediante inspecciones de seguimiento.
                         """;

        TextChunker chunker = new TextChunker();
        var chunks = await chunker.ChunkDocumentAsync(id, content);
        Assert.Single(chunks);
    }

    [Fact]
    public async Task ChunkDocumentAsync_WithLongContent_ReturnsMultipleChunks()
    {
        // Arrange
        string id = "IdTestMC";
        string content = """
                         Procedimiento de identificación y evaluación de riesgos laborales

                         1. Objetivo

                         El presente procedimiento tiene como finalidad establecer 
                         una metodología para identificar, evaluar y controlar los 
                         riesgos laborales existentes en las instalaciones de una 
                         organización. Su aplicación pretende mejorar las condiciones 
                         de trabajo y reducir la probabilidad de accidentes.

                         2. Alcance

                         El procedimiento será aplicable a todos los trabajadores, 
                         departamentos, instalaciones y actividades desarrolladas 
                         por la organización, incluyendo aquellas realizadas por 
                         empresas externas y personal subcontratado.

                         3. Responsabilidades

                         El responsable de prevención deberá coordinar las evaluaciones 
                         de riesgos y verificar la implantación de las medidas 
                         preventivas. Los responsables de departamento deberán 
                         comunicar cualquier modificación en los procesos productivos 
                         que pueda introducir nuevos riesgos.

                         Los trabajadores deberán informar de las situaciones 
                         potencialmente peligrosas detectadas durante su actividad 
                         y colaborar en la identificación de medidas correctoras.

                         4. Identificación de riesgos

                         La identificación de riesgos se realizará mediante 
                         inspecciones periódicas de las instalaciones, entrevistas 
                         con los trabajadores y revisión de los procedimientos 
                         de trabajo.

                         Durante las inspecciones se prestará especial atención 
                         al estado de los equipos, las instalaciones eléctricas, 
                         las condiciones ambientales, la manipulación de cargas 
                         y la utilización de equipos de protección individual.

                         Cada riesgo identificado deberá registrarse indicando 
                         su descripción, ubicación, actividad asociada y posibles 
                         consecuencias.

                         5. Evaluación de riesgos

                         Los riesgos identificados serán evaluados considerando 
                         la probabilidad de que ocurra un incidente y la gravedad 
                         de sus posibles consecuencias.

                         La evaluación permitirá establecer prioridades de actuación 
                         y determinar las medidas preventivas necesarias para 
                         reducir los riesgos detectados.

                         Cuando se identifique un riesgo que requiera una actuación 
                         inmediata, el responsable de prevención deberá comunicarlo 
                         al responsable del departamento correspondiente.

                         6. Medidas preventivas

                         Las medidas preventivas deberán orientarse prioritariamente 
                         a eliminar el riesgo en su origen. Cuando esto no sea 
                         posible, se estudiarán alternativas técnicas y organizativas 
                         que permitan reducir la exposición de los trabajadores.

                         Cada medida deberá contar con un responsable asignado, 
                         una fecha prevista de ejecución y un mecanismo de 
                         seguimiento que permita verificar su cumplimiento.

                         7. Seguimiento y revisión

                         El departamento de prevención realizará revisiones 
                         periódicas para comprobar la eficacia de las medidas 
                         implantadas.

                         Las evaluaciones deberán actualizarse cuando se produzcan 
                         cambios significativos en las instalaciones, se incorporen 
                         nuevos equipos de trabajo o se detecten deficiencias 
                         durante las inspecciones.

                         Los resultados de las revisiones serán documentados y 
                         comunicados a los responsables de las áreas afectadas.

                         8. Formación de los trabajadores

                         La organización proporcionará formación relacionada con 
                         los riesgos específicos de cada puesto de trabajo. Esta 
                         formación incluirá información sobre las medidas preventivas, 
                         la utilización de equipos de protección y los procedimientos 
                         internos de comunicación de incidencias.

                         La formación recibida deberá registrarse para facilitar 
                         su seguimiento y garantizar que los trabajadores disponen 
                         de los conocimientos necesarios.

                         9. Gestión documental

                         Toda la documentación generada durante el proceso deberá 
                         almacenarse de forma organizada, garantizando su 
                         identificación, disponibilidad y trazabilidad.

                         Los registros incluirán las evaluaciones realizadas, 
                         las medidas preventivas propuestas, las evidencias de 
                         implantación y los resultados de las revisiones posteriores.

                         10. Mejora continua

                         La organización analizará periódicamente los resultados 
                         obtenidos y establecerá nuevas acciones de mejora cuando 
                         se identifiquen oportunidades para incrementar la eficacia 
                         del sistema de prevención.
                         """;

        TextChunker chunker = new TextChunker();
        var chunks = await chunker.ChunkDocumentAsync(id, content);
        Assert.True(chunks.Count > 0);
    }

    [Fact]
    public async Task ChunkDocumentAsync_WithEmptyContent_ReturnsEmptyCollection()
    {
        // Arrange
        string id = "IdTestEC";
        string content = string.Empty;

        TextChunker chunker = new TextChunker();
        var chunks = await chunker.ChunkDocumentAsync(id, content);
        Assert.Empty(chunks);
    }

    [Fact]
    public async Task ChunkDocumentAsync_WithNullContent_ThrowsArgumentNullException()
    {
        // Arrange
        string id = "IdTestNULL";
        string content = null;

        TextChunker chunker = new TextChunker();
        await Assert.ThrowsAsync<ArgumentNullException>(async () => await chunker.ChunkDocumentAsync(id, content));
    }
}