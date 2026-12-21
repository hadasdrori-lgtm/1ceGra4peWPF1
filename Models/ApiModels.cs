namespace _1ceGra4peWPF.Models;
public class Person { public int Id { get; set; } public string? Name { get; set; } public string? Email { get; set; } public string? Passw { get; set; } }
public class Artist { public int Id { get; set; } public string? Artistname { get; set; } }
public class Genre { public int Id { get; set; } public string? Genrename { get; set; } }
public class Song { public int Id { get; set; } public string? Title { get; set; } public Artist? Artist { get; set; } public string? Songkey { get; set; } public int Capo { get; set; } public int Likes { get; set; } public Genre? Genre { get; set; } }
public class SongLine { public int Id { get; set; } public int Linenumber { get; set; } public string? Lyrics { get; set; } public double Starttime { get; set; } public Song? Songid { get; set; } }
public class ChordEvent { public int Id { get; set; } public string? Chord { get; set; } public double Timeseconds { get; set; } public Song? Songid { get; set; } }
