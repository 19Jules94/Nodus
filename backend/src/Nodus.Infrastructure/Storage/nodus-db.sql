CREATE TABLE rag_chunks
(
    id                     UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    source_id              UUID    NOT NULL,
    text_chunk             TEXT    NOT NULL,
    embedding_chunk        Vector(1024) NOT NULL,
    position_into_document INTEGER NOT NULL
);