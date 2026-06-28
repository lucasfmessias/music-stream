using Microsoft.EntityFrameworkCore;
using MusicStream.Domain;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace MusicStream.Infrastructure
{
    public class MusicStreamDbContext : DbContext
    {
        public MusicStreamDbContext(DbContextOptions<MusicStreamDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Band> Bands { get; set; }
        public DbSet<Album> Albums { get; set; }
        public DbSet<Music> Musics { get; set; }
        public DbSet<Playlist> Playlists { get; set; }
        public DbSet<PlaylistMusic> PlaylistMusics { get; set; }
        public DbSet<Favorite> Favorites { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<Subscription> Subscriptions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User
            modelBuilder.Entity<User>().HasKey(u => u.Id);
            modelBuilder.Entity<User>().Property(u => u.Email).IsRequired().HasMaxLength(100);
            modelBuilder.Entity<User>().Property(u => u.Password).IsRequired().HasMaxLength(255);
            modelBuilder.Entity<User>().Property(u => u.Name).IsRequired().HasMaxLength(100);
            modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();

            // Band
            modelBuilder.Entity<Band>().HasKey(b => b.Id);
            modelBuilder.Entity<Band>().Property(b => b.Name).IsRequired().HasMaxLength(100);
            modelBuilder.Entity<Band>().Property(b => b.Description).HasMaxLength(500);

            // Album
            modelBuilder.Entity<Album>().HasKey(a => a.Id);
            modelBuilder.Entity<Album>().Property(a => a.Title).IsRequired().HasMaxLength(100);
            modelBuilder.Entity<Album>().HasOne(a => a.Band).WithMany(b => b.Albums).HasForeignKey(a => a.BandId).OnDelete(DeleteBehavior.Cascade);

            // Music
            modelBuilder.Entity<Music>().HasKey(m => m.Id);
            modelBuilder.Entity<Music>().Property(m => m.Title).IsRequired().HasMaxLength(100);
            modelBuilder.Entity<Music>().HasOne(m => m.Album).WithMany(a => a.Musics).HasForeignKey(m => m.AlbumId).OnDelete(DeleteBehavior.Cascade);

            // Playlist
            modelBuilder.Entity<Playlist>().HasKey(p => p.Id);
            modelBuilder.Entity<Playlist>().Property(p => p.Name).IsRequired().HasMaxLength(100);
            modelBuilder.Entity<Playlist>().HasOne(p => p.User).WithMany(u => u.Playlists).HasForeignKey(p => p.UserId).OnDelete(DeleteBehavior.Cascade);

            // PlaylistMusic
            modelBuilder.Entity<PlaylistMusic>().HasKey(pm => pm.Id);
            modelBuilder.Entity<PlaylistMusic>().HasOne(pm => pm.Playlist).WithMany(p => p.PlaylistMusics).HasForeignKey(pm => pm.PlaylistId).OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<PlaylistMusic>().HasOne(pm => pm.Music).WithMany(m => m.PlaylistMusics).HasForeignKey(pm => pm.MusicId).OnDelete(DeleteBehavior.Cascade);

            // Favorite
            modelBuilder.Entity<Favorite>().HasKey(f => f.Id);
            modelBuilder.Entity<Favorite>().HasOne(f => f.User).WithMany(u => u.Favorites).HasForeignKey(f => f.UserId).OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Favorite>().HasOne(f => f.Music).WithMany(m => m.Favorites).HasForeignKey(f => f.MusicId).OnDelete(DeleteBehavior.NoAction);
            modelBuilder.Entity<Favorite>().HasOne(f => f.Band).WithMany(b => b.Favorites).HasForeignKey(f => f.BandId).OnDelete(DeleteBehavior.NoAction);

            // Transaction
            modelBuilder.Entity<Transaction>().HasKey(t => t.Id);
            modelBuilder.Entity<Transaction>().Property(t => t.Amount).HasPrecision(10, 2);
            modelBuilder.Entity<Transaction>().HasOne(t => t.User).WithMany(u => u.Transactions).HasForeignKey(t => t.UserId).OnDelete(DeleteBehavior.Cascade);

            // Subscription
            modelBuilder.Entity<Subscription>().HasKey(s => s.Id);
            modelBuilder.Entity<Subscription>().Property(s => s.Name).IsRequired().HasMaxLength(50);
            modelBuilder.Entity<Subscription>().Property(s => s.MonthlyPrice).HasPrecision(10, 2);

            // Seed básico
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // Bandas
            modelBuilder.Entity<Band>().HasData(
                new Band { Id = 1, Name = "The Beatles", Description = "Lenda do rock", CreatedAt = new DateTime(2024, 1, 1) },
                new Band { Id = 2, Name = "Pink Floyd", Description = "Progressivo", CreatedAt = new DateTime(2024, 1, 1) },
                new Band { Id = 3, Name = "Queen", Description = "Rock clássico", CreatedAt = new DateTime(2024, 1, 1) }
            );

            // Álbuns
            modelBuilder.Entity<Album>().HasData(
                new Album { Id = 1, BandId = 1, Title = "Abbey Road", ReleaseYear = 1969, CreatedAt = new DateTime(2024, 1, 1) },
                new Album { Id = 2, BandId = 2, Title = "The Wall", ReleaseYear = 1979, CreatedAt = new DateTime(2024, 1, 1) },
                new Album { Id = 3, BandId = 3, Title = "A Night at the Opera", ReleaseYear = 1975, CreatedAt = new DateTime(2024, 1, 1) }
            );

            // Músicas
            modelBuilder.Entity<Music>().HasData(
                new Music { Id = 1, AlbumId = 1, Title = "Come Together", DurationSeconds = 259, TrackNumber = 1, CreatedAt = new DateTime(2024, 1, 1) },
                new Music { Id = 2, AlbumId = 1, Title = "Something", DurationSeconds = 183, TrackNumber = 2, CreatedAt = new DateTime(2024, 1, 1) },
                new Music { Id = 3, AlbumId = 2, Title = "In the Flesh?", DurationSeconds = 119, TrackNumber = 1, CreatedAt = new DateTime(2024, 1, 1) },
                new Music { Id = 4, AlbumId = 3, Title = "Bohemian Rhapsody", DurationSeconds = 354, TrackNumber = 1, CreatedAt = new DateTime(2024, 1, 1) }
            );

            // Subscriptions
            modelBuilder.Entity<Subscription>().HasData(
                new Subscription { Id = 1, Name = "free", MonthlyPrice = 0, Description = "Acesso limitado" },
                new Subscription { Id = 2, Name = "basic", MonthlyPrice = 9.99m, Description = "Sem anúncios" },
                new Subscription { Id = 3, Name = "premium", MonthlyPrice = 20.00m, Description = "Qualidade máxima" }
            );
        }
    }
}
