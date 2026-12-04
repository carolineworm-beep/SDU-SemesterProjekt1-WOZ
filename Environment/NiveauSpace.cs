using cs.Core;
using cs.Utils;

namespace cs.Environment;

public class NiveauSpace : Space
{
    // Felter
    readonly StatThresholds thresholds;
    readonly string lowFile;
    readonly string mediumFile;
    readonly string highFile;

    // Konstruktør
    public NiveauSpace(string name, StatThresholds thresholds,
        string lowFile, string mediumFile, string highFile) : base(name)
    {
        this.thresholds = thresholds;
        this.lowFile = lowFile;
        this.mediumFile = mediumFile;
        this.highFile = highFile;
    }

    // Metoder, visning
    public override void ShowLore(Context context)
    {
        string file = thresholds.GetLevel(context) switch
        {
            StatLevel.High => highFile,
            StatLevel.Medium => mediumFile,
            _ => lowFile
        };

        Reader.TypeWriter(file, 45);
    }
}