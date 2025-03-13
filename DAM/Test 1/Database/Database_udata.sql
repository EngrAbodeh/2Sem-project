CREATE TABLE media (
    id SERIAL PRIMARY KEY,
    filename TEXT NOT NULL,
    size BIGINT NOT NULL,
    type TEXT NOT NULL,
    upload_timestamp TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    path TEXT NOT NULL, -- Stores the absolute file path (e.g., C:\uploads\video1.mp4)
    tags TEXT[], -- Searchable tags
    metadata JSONB, -- Video/image metadata
    transformations JSONB DEFAULT '{}' -- Stores paths to thumbnails, resized images, or compressed videos
);
