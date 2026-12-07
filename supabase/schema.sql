-- ============================================================================
-- KINO ARCHIVE — Supabase PostgreSQL Schema & Seed Data
-- Run this script in the Supabase SQL Editor before starting the application.
-- ============================================================================

-- 1. Users table (custom lightweight auth for exam/demo use)
CREATE TABLE IF NOT EXISTS public.app_users (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    display_name TEXT NOT NULL,
    email TEXT NOT NULL UNIQUE,
    password TEXT NOT NULL,
    has_completed_onboarding BOOLEAN NOT NULL DEFAULT FALSE,
    preferred_genre_ids INTEGER[] NOT NULL DEFAULT '{}',
    default_sort TEXT NOT NULL DEFAULT 'popularity.desc',
    created_at TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

-- 2. Personal Library (Favorites, Watchlist, Watched, Rewatchables)
CREATE TABLE IF NOT EXISTS public.user_library (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    user_id UUID NOT NULL REFERENCES public.app_users(id) ON DELETE CASCADE,
    tmdb_movie_id INTEGER NOT NULL,
    title TEXT NOT NULL,
    poster_path TEXT,
    genres TEXT NOT NULL DEFAULT '',
    release_year INTEGER,
    vote_average NUMERIC(4,2) NOT NULL DEFAULT 0,
    collection_name TEXT NOT NULL DEFAULT 'Favorites',
    created_at TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    UNIQUE (user_id, tmdb_movie_id)
);

-- 3. Watch History
CREATE TABLE IF NOT EXISTS public.watch_history (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    user_id UUID NOT NULL REFERENCES public.app_users(id) ON DELETE CASCADE,
    tmdb_movie_id INTEGER NOT NULL,
    title TEXT NOT NULL,
    poster_path TEXT,
    watched_at TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    note TEXT NOT NULL DEFAULT ''
);

-- 4. Community Movie Reviews
CREATE TABLE IF NOT EXISTS public.movie_reviews (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    user_id UUID NOT NULL REFERENCES public.app_users(id) ON DELETE CASCADE,
    user_display_name TEXT NOT NULL,
    tmdb_movie_id INTEGER NOT NULL,
    movie_title TEXT NOT NULL,
    rating INTEGER NOT NULL CHECK (rating BETWEEN 1 AND 5),
    comment TEXT NOT NULL,
    created_at TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

-- Helpful indexes
CREATE INDEX IF NOT EXISTS idx_user_library_user ON public.user_library(user_id);
CREATE INDEX IF NOT EXISTS idx_watch_history_user_time ON public.watch_history(user_id, watched_at DESC);
CREATE INDEX IF NOT EXISTS idx_movie_reviews_movie ON public.movie_reviews(tmdb_movie_id, created_at DESC);

-- ============================================================================
-- Permissive RLS Policies & Role Grants for Rapid Exam Testing
-- ============================================================================
GRANT USAGE ON SCHEMA public TO anon, authenticated;
GRANT ALL ON TABLE public.app_users, public.user_library, public.watch_history, public.movie_reviews TO anon, authenticated;

ALTER TABLE public.app_users ENABLE ROW LEVEL SECURITY;
ALTER TABLE public.user_library ENABLE ROW LEVEL SECURITY;
ALTER TABLE public.watch_history ENABLE ROW LEVEL SECURITY;
ALTER TABLE public.movie_reviews ENABLE ROW LEVEL SECURITY;

DROP POLICY IF EXISTS "Allow all on app_users" ON public.app_users;
CREATE POLICY "Allow all on app_users" ON public.app_users FOR ALL USING (true) WITH CHECK (true);

DROP POLICY IF EXISTS "Allow all on user_library" ON public.user_library;
CREATE POLICY "Allow all on user_library" ON public.user_library FOR ALL USING (true) WITH CHECK (true);

DROP POLICY IF EXISTS "Allow all on watch_history" ON public.watch_history;
CREATE POLICY "Allow all on watch_history" ON public.watch_history FOR ALL USING (true) WITH CHECK (true);

DROP POLICY IF EXISTS "Allow all on movie_reviews" ON public.movie_reviews;
CREATE POLICY "Allow all on movie_reviews" ON public.movie_reviews FOR ALL USING (true) WITH CHECK (true);

-- ============================================================================
-- Seed Data: Returning Demo User & Initial Library / History / Reviews
-- ============================================================================
INSERT INTO public.app_users (id, display_name, email, password, has_completed_onboarding, preferred_genre_ids, default_sort)
VALUES (
    '11111111-1111-1111-1111-111111111111',
    'Clara Vance',
    'demo@cinema.local',
    'Demo1234!',
    TRUE,
    ARRAY[878, 18, 53], -- Sci-Fi, Drama, Thriller
    'vote_average.desc'
)
ON CONFLICT (email) DO UPDATE SET
    display_name = EXCLUDED.display_name,
    password = EXCLUDED.password,
    has_completed_onboarding = TRUE,
    preferred_genre_ids = ARRAY[878, 18, 53];

-- Seed Library for demo user (real TMDB IDs: Dune: Part Two, Blade Runner 2049, Parasite, In the Mood for Love)
INSERT INTO public.user_library (user_id, tmdb_movie_id, title, poster_path, genres, release_year, vote_average, collection_name)
VALUES
    ('11111111-1111-1111-1111-111111111111', 335984, 'Blade Runner 2049', '/gajva2L0rPYkEWjzgFlBXCAVBE5.jpg', 'Science Fiction, Drama', 2017, 7.60, 'Favorites'),
    ('11111111-1111-1111-1111-111111111111', 496243, 'Parasite', '/7IiTTgloJzvGI1TAYymCfbfl3vT.jpg', 'Comedy, Thriller, Drama', 2019, 8.50, 'Rewatchables'),
    ('11111111-1111-1111-1111-111111111111', 843, 'In the Mood for Love', '/iYypPT4bhqXfq1b6EnmxvRt6b2Y.jpg', 'Drama, Romance', 2000, 8.10, 'Favorites'),
    ('11111111-1111-1111-1111-111111111111', 693134, 'Dune: Part Two', '/1pdfLvkbY9ohJlCjQH2CZjjYVvJ.jpg', 'Science Fiction, Adventure', 2024, 8.20, 'Watchlist')
ON CONFLICT (user_id, tmdb_movie_id) DO NOTHING;

-- Seed Watch History
INSERT INTO public.watch_history (user_id, tmdb_movie_id, title, poster_path, watched_at, note)
VALUES
    ('11111111-1111-1111-1111-111111111111', 335984, 'Blade Runner 2049', '/gajva2L0rPYkEWjzgFlBXCAVBE5.jpg', NOW() - INTERVAL '2 days', '35mm archival screening — Roger Deakins framing still unmatched.'),
    ('11111111-1111-1111-1111-111111111111', 496243, 'Parasite', '/7IiTTgloJzvGI1TAYymCfbfl3vT.jpg', NOW() - INTERVAL '6 days', 'Completed full featurette & director commentary.'),
    ('11111111-1111-1111-1111-111111111111', 843, 'In the Mood for Love', '/iYypPT4bhqXfq1b6EnmxvRt6b2Y.jpg', NOW() - INTERVAL '14 days', 'Watched 4K restoration.');

-- Seed Community Reviews across multiple films for rich rating distribution graphs
INSERT INTO public.movie_reviews (user_id, user_display_name, tmdb_movie_id, movie_title, rating, comment, created_at)
VALUES
    ('11111111-1111-1111-1111-111111111111', 'Clara Vance', 335984, 'Blade Runner 2049', 5, 'A meditative neo-noir monument. Every frame feels sculpted out of amber, concrete, and rain.', NOW() - INTERVAL '2 days'),
    ('11111111-1111-1111-1111-111111111111', 'Marcus Thorne', 335984, 'Blade Runner 2049', 5, 'Slow-burn science fiction that rewards patience and large-format sound.', NOW() - INTERVAL '5 days'),
    ('11111111-1111-1111-1111-111111111111', 'Elena Rostova', 335984, 'Blade Runner 2049', 4, 'Gorgeous cinematography; the pacing in the second act is deliberate but hypnotic.', NOW() - INTERVAL '9 days'),
    ('11111111-1111-1111-1111-111111111111', 'Clara Vance', 496243, 'Parasite', 5, 'Razor-sharp architectural storytelling. The tonal pivot at the midpoint is surgical.', NOW() - INTERVAL '6 days'),
    ('11111111-1111-1111-1111-111111111111', 'Julian Mercer', 496243, 'Parasite', 5, 'Not a single wasted scene or camera movement.', NOW() - INTERVAL '10 days'),
    ('11111111-1111-1111-1111-111111111111', 'Sora Takahashi', 843, 'In the Mood for Love', 5, 'Restraint turned into pure cinema. The corridor compositions linger for weeks.', NOW() - INTERVAL '12 days'),
    ('11111111-1111-1111-1111-111111111111', 'David K.', 843, 'In the Mood for Love', 4, 'Delicate score and unforgettable color palette.', NOW() - INTERVAL '18 days'),
    ('11111111-1111-1111-1111-111111111111', 'Clara Vance', 693134, 'Dune: Part Two', 4, 'Monumental scale and tactile sound design, especially in the monochrome Giedi Prime sequence.', NOW() - INTERVAL '4 days');
