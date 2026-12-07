# Moviewrap

**Moviewrap** is a full-stack movie catalog, personal collection, screening history, and community review web application built with **Blazor Web App (.NET 10, Interactive Server)**, **Tailwind CSS v4**, **Supabase (PostgreSQL + PostgREST)**, and the **TMDB API**.

## Features

- **Browse & Discovery (`/`, `/browse`)**
  - Edge-to-edge featured movie hero (defaults to *Spider-Man: Into the Spider-Verse* when signed out, or your most recently reviewed film when signed in) with an animated 3-color poster gradient background.
  - Live TMDB search, genre & decade filters, and sorting (`Popular`, `Top Rated`, `Newest`, `A–Z`).
  - Personalized **Recommended For You** strip based on your saved genre interests.
  - Interactive movie detail modal with synopsis, compact cast, official YouTube trailer tile, community rating & 1–5 star distribution graph, top 3 comments, and a floating glassy action dock (**Add to Collection**, **Mark as Watched**, **Write a Review**).
- **My Library (`/library`)**
  - Organize saved films across built-in and custom playlist-style collections (`Favorites`, `Watchlist`, `Watched`, `Rewatchables`, or custom folders).
  - Filter by collection, genre, or search query, and use **Quick Edit** mode to bulk-move or remove multiple films at once.
- **Viewing History (`/history`)**
  - Chronological screening ledger with search, individual delete, **Clear All**, and full movie detail modal support.
- **Reviews & Ratings (`/reviews`, `/reviews/{TmdbMovieId}`)**
  - Horizontally scrollable watched-films poster carousel with center-focus title animation and poster-reactive 3-color blob background.
  - 1–5 star rating distribution breakdown, community average score, and validated review submission.
- **Authentication & Onboarding (`/auth`, `/login`, `/register`)**
  - Email/password sign-in and registration backed by Supabase, with a first-time genre/film onboarding modal for new accounts.
- **Settings (`/settings`)**
  - Update display name, default browse sort order, and preferred genres, plus a persistent **Light / Dark Mode** toggle in the floating sticky header.

## Tech Stack

- **Frontend:** Blazor Web App (.NET 10, Interactive Server), Tailwind CSS v4, custom `OV Soge` + `Helvetica Neue` typography
- **Movie Data:** TMDB API v3 (`HttpClient` + `System.Text.Json`)
- **Database:** Supabase PostgreSQL via PostgREST (`app_users`, `user_library`, `watch_history`, `movie_reviews`)
- **Deployment:** Multi-stage `Dockerfile` (.NET 10 SDK + Node.js 20 + .NET 10 ASP.NET Runtime)

## Setup & Deployment

1. **Database:** Run `supabase/schema.sql` in your Supabase SQL Editor.
2. **Environment Variables:** Configure the following on your host (or in `appsettings.Development.json` locally):
   - `Supabase__Url`
   - `Supabase__AnonKey`
   - `Tmdb__BearerToken`
3. **Run Locally:**
   ```bash
   npm install
   npm run build:css
   dotnet run
   ```
