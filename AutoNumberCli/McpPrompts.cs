using ModelContextProtocol.Server;
using System.ComponentModel;

namespace AutoNumber.Cli;

/// <summary>
/// Ready-made requests a chat app can offer in its menu, for users who do not know what to ask.
/// Written in German like the app; the assistant answers in the user's language anyway.
/// </summary>
[McpServerPromptType]
public static class McpPrompts
{
    [McpServerPrompt(Name = "namensliste", Title = "Namensliste als Tabelle")]
    [Description("Erstellt aus den nummerierten Bildern eines Ordners eine Tabelle mit Bild, Nummer, Reihe und Name.")]
    public static string NameList(
        [Description("Ordner mit den Bildern, z. B. Beck. Leer = alle eingerichteten Bilderordner.")] string? ordner = null) =>
        $"Lies die mit AutoNumber nummerierten Bilder {where(ordner)} (list_numbered_images, mit Unterordnern) und erstelle daraus "
        + "eine Excel-Tabelle mit den Spalten Bild (Titel), Datei, Nummer, Reihe, Name. Eine Zeile je Person, auch die ohne Namen. "
        + "Mehrere Fassungen desselben Fotos (gleiches sourcePhoto) bitte nur einmal aufnehmen und mir sagen, welche du genommen hast.";

    [McpServerPrompt(Name = "unbekannte", Title = "Wer ist noch unbekannt?")]
    [Description("Zeigt je Bild, welche Nummern noch keinen Namen haben.")]
    public static string Unknown(
        [Description("Ordner mit den Bildern. Leer = alle eingerichteten Bilderordner.")] string? ordner = null) =>
        $"Lies die mit AutoNumber nummerierten Bilder {where(ordner)} (list_numbered_images mit compact=true, mit Unterordnern) "
        + "und gib mir je Bild eine kurze Übersicht: Titel, wie viele Personen benannt sind und welche Nummern noch fehlen. "
        + "Beginne mit den Bildern, bei denen am wenigsten fehlt.";

    [McpServerPrompt(Name = "person_suchen", Title = "Person auf den Bildern suchen")]
    [Description("Sucht eine Person in allen nummerierten Bildern und zeigt, wo sie steht.")]
    public static string FindPerson(
        [Description("Name der Person, z. B. Hans Müller")] string name) =>
        $"Suche \"{name}\" in den nummerierten Bildern (find_person). Nenne die Bilder mit Nummer und Reihe und zeige mir jedes Bild "
        + "mit markierter Nummer (show_numbered_image mit highlight, photoOnly=true). Wenn mehrere Personen so heißen könnten "
        + "(z. B. Mutter und Tochter), weise mich darauf hin, statt sie zusammenzufassen.";

    private static string where(string? folder) =>
        string.IsNullOrWhiteSpace(folder) ? "in meinen Bilderordnern" : $"im Ordner \"{folder.Trim()}\"";
}
