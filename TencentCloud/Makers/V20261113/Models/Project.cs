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

    public class Project : TencentCloud.Common.AbstractModel
    {
        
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
        /// <p>Project status. Valid values: Normal, Ban, Unlink, Process, Pending, and Offline.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>Site ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneId")]
        public string ZoneId{ get; set; }

        /// <summary>
        /// <p>Acceleration region. Valid values: mainland, overseas, and global.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Area")]
        public string Area{ get; set; }

        /// <summary>
        /// <p>Code source. Valid values: Github, Gitee, Coding, Upload, Gitlab, Bitbucket, and Cnb.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Provider")]
        public string Provider{ get; set; }

        /// <summary>
        /// <p>Creation source. Valid values: Template, Custom, CLI, and Guest.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Channel")]
        public string Channel{ get; set; }

        /// <summary>
        /// <p>Preset domain name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PresetDomain")]
        public string PresetDomain{ get; set; }

        /// <summary>
        /// <p>Preset domain name status.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PresetDomainStatus")]
        public string PresetDomainStatus{ get; set; }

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
        /// <p>Node.js version.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodejsVersion")]
        public string NodejsVersion{ get; set; }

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
        /// <p>Preview branch.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RepoPreBranches")]
        public string[] RepoPreBranches{ get; set; }

        /// <summary>
        /// <p>Deployment region.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Regions")]
        public Regions Regions{ get; set; }

        /// <summary>
        /// <p>Environment variable.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnvVars")]
        public ProjectEnvVar[] EnvVars{ get; set; }

        /// <summary>
        /// <p>Custom domain.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomDomains")]
        public CustomDomainItem[] CustomDomains{ get; set; }

        /// <summary>
        /// <p>Latest deployment.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Deployment")]
        public ProjectDeployment Deployment{ get; set; }

        /// <summary>
        /// <p>Whether it is an Agent project. 1: Yes; 0: No.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsAgent")]
        public long? IsAgent{ get; set; }

        /// <summary>
        /// <p>Agent framework. This field is empty for non-Agent projects.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AgentFramework")]
        public string AgentFramework{ get; set; }

        /// <summary>
        /// <p>Whether a user-level wildcard domain is matched. 1: Yes; 0: No.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsTld")]
        public long? IsTld{ get; set; }

        /// <summary>
        /// <p>Creation time.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreatedOn")]
        public string CreatedOn{ get; set; }

        /// <summary>
        /// <p>Update time.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModifiedOn")]
        public string ModifiedOn{ get; set; }

        /// <summary>
        /// <p>Build specification customer contract.</p><p>Enumeration values:</p><ul><li>standard: 4C6G, default tier, available for all plans.</li><li>enhanced: 8C14G, available for Pro and higher plans. If declared in a lower-tier plan, it is processed as standard and a prompt to upgrade is displayed.</li></ul><p>Default value: standard.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BuildMachine")]
        public string BuildMachine{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ProjectId", this.ProjectId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "ZoneId", this.ZoneId);
            this.SetParamSimple(map, prefix + "Area", this.Area);
            this.SetParamSimple(map, prefix + "Provider", this.Provider);
            this.SetParamSimple(map, prefix + "Channel", this.Channel);
            this.SetParamSimple(map, prefix + "PresetDomain", this.PresetDomain);
            this.SetParamSimple(map, prefix + "PresetDomainStatus", this.PresetDomainStatus);
            this.SetParamSimple(map, prefix + "RootDir", this.RootDir);
            this.SetParamSimple(map, prefix + "OutputDir", this.OutputDir);
            this.SetParamSimple(map, prefix + "BuildCmd", this.BuildCmd);
            this.SetParamSimple(map, prefix + "InstallCmd", this.InstallCmd);
            this.SetParamSimple(map, prefix + "Framework", this.Framework);
            this.SetParamSimple(map, prefix + "NodejsVersion", this.NodejsVersion);
            this.SetParamSimple(map, prefix + "RepoUrl", this.RepoUrl);
            this.SetParamSimple(map, prefix + "RepoOwner", this.RepoOwner);
            this.SetParamSimple(map, prefix + "RepoName", this.RepoName);
            this.SetParamSimple(map, prefix + "RepoBranch", this.RepoBranch);
            this.SetParamArraySimple(map, prefix + "RepoPreBranches.", this.RepoPreBranches);
            this.SetParamObj(map, prefix + "Regions.", this.Regions);
            this.SetParamArrayObj(map, prefix + "EnvVars.", this.EnvVars);
            this.SetParamArrayObj(map, prefix + "CustomDomains.", this.CustomDomains);
            this.SetParamObj(map, prefix + "Deployment.", this.Deployment);
            this.SetParamSimple(map, prefix + "IsAgent", this.IsAgent);
            this.SetParamSimple(map, prefix + "AgentFramework", this.AgentFramework);
            this.SetParamSimple(map, prefix + "IsTld", this.IsTld);
            this.SetParamSimple(map, prefix + "CreatedOn", this.CreatedOn);
            this.SetParamSimple(map, prefix + "ModifiedOn", this.ModifiedOn);
            this.SetParamSimple(map, prefix + "BuildMachine", this.BuildMachine);
        }
    }
}

