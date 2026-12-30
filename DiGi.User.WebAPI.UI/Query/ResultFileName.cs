using System;
using System.Linq;

namespace DiGi.User.WebAPI.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Names a result file of a workflow, the way the Nodes tab lists it: the file name the script gave it, or for a list of objects, which has none, the workflow, the output and the start of the identifier.
        /// <para><c>nodeResultFileName</c> of <c>wwwroot/js/user.js</c> follows the same rule, so a file is called the same in the list, in the save window and in the zip.</para>
        /// </summary>
        /// <param name="workflowName">The name of the workflow. This value can be null.</param>
        /// <param name="outputName">The name of the output. This value can be null.</param>
        /// <param name="sha256">The identifier of the artifact. This value can be null.</param>
        /// <param name="fileName">The file name of an artifact that is a file, or null for a list of objects.</param>
        /// <returns>The name, without the <c>.gz</c> of the stored file and with no character a file name may not hold.</returns>
        public static string ResultFileName(string? workflowName, string? outputName, string? sha256, string? fileName = null)
        {
            string result = !string.IsNullOrWhiteSpace(fileName)
                ? fileName
                : string.Join("-", new[] { workflowName, string.IsNullOrWhiteSpace(outputName) ? "result" : outputName, sha256?[..Math.Min(12, sha256.Length)] }.Where(x => !string.IsNullOrWhiteSpace(x))) + ".json";

            return string.Concat(result.Select(x => char.IsControl(x) || "\\/:*?\"<>|".Contains(x) ? '_' : x));
        }
    }
}
