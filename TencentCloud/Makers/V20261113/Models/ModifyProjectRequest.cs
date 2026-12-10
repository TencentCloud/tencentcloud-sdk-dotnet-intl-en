/*
 * Copyright (c) 2018-2025 Tencent. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */

namespace TencentCloud.Makers.V20261113.Models
{
    using System.Collections.Generic;

    public class ModifyProjectRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Makers site ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneId")]
        public string ZoneId{ get; set; }

        /// <summary>
        /// <p>Project ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProjectId")]
        public string ProjectId{ get; set; }

        /// <summary>
        /// <p>Project name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>Project root directory.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RootDir")]
        public string RootDir{ get; set; }

        /// <summary>
        /// <p>Build artifact directory.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutputDir")]
        public string OutputDir{ get; set; }

        /// <summary>
        /// <p>Build command.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BuildCmd")]
        public string BuildCmd{ get; set; }

        /// <summary>
        /// <p>Install command.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstallCmd")]
        public string InstallCmd{ get; set; }

        /// <summary>
        /// <p>Framework.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Framework")]
        public string Framework{ get; set; }

        /// <summary>
        /// <p>Cover URL.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CoverUrl")]
        public string CoverUrl{ get; set; }

        /// <summary>
        /// <p>Node.js version.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeJsVersion")]
        public string NodeJsVersion{ get; set; }

        /// <summary>
        /// <p>Build specification.</p><p>Valid values:</p><ul><li>standard: 4C6G, the default specification, available for all plans.</li><li>enhanced: 8C14G, available for Pro and higher plans. If declared in a lower plan, it is processed as standard and a prompt to upgrade is displayed.</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BuildMachine")]
        public string BuildMachine{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ZoneId", this.ZoneId);
            this.SetParamSimple(map, prefix + "ProjectId", this.ProjectId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "RootDir", this.RootDir);
            this.SetParamSimple(map, prefix + "OutputDir", this.OutputDir);
            this.SetParamSimple(map, prefix + "BuildCmd", this.BuildCmd);
            this.SetParamSimple(map, prefix + "InstallCmd", this.InstallCmd);
            this.SetParamSimple(map, prefix + "Framework", this.Framework);
            this.SetParamSimple(map, prefix + "CoverUrl", this.CoverUrl);
            this.SetParamSimple(map, prefix + "NodeJsVersion", this.NodeJsVersion);
            this.SetParamSimple(map, prefix + "BuildMachine", this.BuildMachine);
        }
    }
}

