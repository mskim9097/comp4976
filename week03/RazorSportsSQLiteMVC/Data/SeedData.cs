using Microsoft.EntityFrameworkCore;
using RazorSports.Models;

namespace RazorSports.Data;

public static class SeedData
{
    // this is an extension method to the ModelBuilder class
    public static void Seed(this ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Team>().HasData(
            GetTeams()
        );
        modelBuilder.Entity<Player>().HasData(
            GetPlayers()
        );
    }
    public static List<Team> GetTeams()
    {
        List<Team> teams = new List<Team>() {
            new Team() {    // 1
                TeamName="Canucks",
                City="Vancouver",
                Country="Canada",
                HomeStadium="Rogers Arena"
            },
            new Team() {    //2
                TeamName="Sharks",
                City="San Jose",
                Country="USA",
                HomeStadium="SAP Center"
            },
            new Team() {    // 3
                TeamName="Oilers",
                City="Edmonton",
                Country="Canada",
                HomeStadium="Rogers Place"
            },
            new Team() {    // 4
                TeamName="Flames",
                City="Calgary",
                Country="Canada",
                HomeStadium="Scotiabank Saddledome"
            },
            new Team() {    // 5
                TeamName="Leafs",
                City="Toronto",
                Country="Canada",
                HomeStadium="Scotiabank Arena"
            },
            new Team() {    // 6
                TeamName="Ducks",
                City="Anaheim",
                Country="USA",
                HomeStadium="Honda Center"
            },
            new Team() {    // 7
                TeamName="Lightening",
                City="Tampa Bay",
                Country="USA",
                HomeStadium="Amalie Arena"

            },
            new Team() {    // 8
                TeamName="Blackhawks",
                City="Chicago",
                Country="USA",
                HomeStadium="United Center"
            },
        };

        return teams;
    }

    public static List<Player> GetPlayers()
    {
        List<Player> players = new List<Player>() {
            new Player {
                PlayerId = 1,
                FirstName = "Sven",
                LastName = "Baertschi",
                TeamName = "Canucks",
                Position = "Forward"
            },
            new Player {
                PlayerId = 2,
                FirstName = "Hendrik",
                LastName = "Sedin",
                TeamName = "Canucks",
                Position = "Left Wing"
            },
            new Player {
                PlayerId = 3,
                FirstName = "John",
                LastName = "Rooster",
                TeamName = "Flames",
                Position = "Right Wing"
            },
            new Player {
                PlayerId = 4,
                FirstName = "Bob",
                LastName = "Plumber",
                TeamName = "Oilers",
                Position = "Defense"
            },
        };

        return players;
    }
}