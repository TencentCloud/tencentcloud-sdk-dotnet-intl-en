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

    public class CreateProjectRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Makers site ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneId")]
        public string ZoneId{ get; set; }

        /// <summary>
        /// <p>Project name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>Creation source. Valid values: Template, Custom, CLI, and Guest.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Channel")]
        public string Channel{ get; set; }

        /// <summary>
        /// <p>Code source. Valid values: Upload, Github, Gitee, Gitlab, and Coding.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Provider")]
        public string Provider{ get; set; }

        /// <summary>
        /// <p>Access party identifier.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Source")]
        public string Source{ get; set; }

        /// <summary>
        /// <p>Acceleration region. Valid values: mainland, overseas, and global.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Area")]
        public string Area{ get; set; }

        /// <summary>
        /// <p>Node.js version. Valid values: 14.21.3, 16.20.2, 18.20.4, 20.18.0, 22.11.0, 22.17.1, 22.21.1, 24.5.0, 24.11.0, and 24.18.0.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeJsVersion")]
        public string NodeJsVersion{ get; set; }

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
        /// <p>Template ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TemplateId")]
        public string TemplateId{ get; set; }

        /// <summary>
        /// <p>Repository URL.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RepoUrl")]
        public string RepoUrl{ get; set; }

        /// <summary>
        /// <p>Repository owner.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RepoOwner")]
        public string RepoOwner{ get; set; }

        /// <summary>
        /// <p>Repository name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RepoName")]
        public string RepoName{ get; set; }

        /// <summary>
        /// <p>Production branch.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RepoBranch")]
        public string RepoBranch{ get; set; }

        /// <summary>
        /// <p>Initial environment variables.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnvVars")]
        public EnvVar[] EnvVars{ get; set; }

        /// <summary>
        /// <p>Coding namespace. Used when Provider is Coding.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Namespace")]
        public string Namespace{ get; set; }

        /// <summary>
        /// <p>Coding project ID. Used when Provider is Coding.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CodingProjectId")]
        public long? CodingProjectId{ get; set; }

        /// <summary>
        /// <p>Build specifications.</p><p>Valid values:</p><ul><li>standard: 4C6G, the default specification, available for all plans.</li><li>enhanced: 8C14G, available for Pro plan and above. If declared in a lower-tier plan, it will be processed as standard and a prompt to upgrade will be issued.</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BuildMachine")]
        public string BuildMachine{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ZoneId", this.ZoneId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Channel", this.Channel);
            this.SetParamSimple(map, prefix + "Provider", this.Provider);
            this.SetParamSimple(map, prefix + "Source", this.Source);
            this.SetParamSimple(map, prefix + "Area", this.Area);
            this.SetParamSimple(map, prefix + "NodeJsVersion", this.NodeJsVersion);
            this.SetParamSimple(map, prefix + "RootDir", this.RootDir);
            this.SetParamSimple(map, prefix + "OutputDir", this.OutputDir);
            this.SetParamSimple(map, prefix + "BuildCmd", this.BuildCmd);
            this.SetParamSimple(map, prefix + "InstallCmd", this.InstallCmd);
            this.SetParamSimple(map, prefix + "Framework", this.Framework);
            this.SetParamSimple(map, prefix + "TemplateId", this.TemplateId);
            this.SetParamSimple(map, prefix + "RepoUrl", this.RepoUrl);
            this.SetParamSimple(map, prefix + "RepoOwner", this.RepoOwner);
            this.SetParamSimple(map, prefix + "RepoName", this.RepoName);
            this.SetParamSimple(map, prefix + "RepoBranch", this.RepoBranch);
            this.SetParamArrayObj(map, prefix + "EnvVars.", this.EnvVars);
            this.SetParamSimple(map, prefix + "Namespace", this.Namespace);
            this.SetParamSimple(map, prefix + "CodingProjectId", this.CodingProjectId);
            this.SetParamSimple(map, prefix + "BuildMachine", this.BuildMachine);
        }
    }
}

