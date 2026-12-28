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

    public class CreateDeploymentRequest : TencentCloud.Common.AbstractModel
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
        /// <p>Trigger source. Valid values: Github, ReDeploy, Api, Webhook, Upload, Coding, Gitee, and Gitlab.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ViaMeta")]
        public string ViaMeta{ get; set; }

        /// <summary>
        /// <p>Environment slug. Valid values: Production, Preview, or a custom environment.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Env")]
        public string Env{ get; set; }

        /// <summary>
        /// <p>Code source. Pass in Upload for uploaded artifacts.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Provider")]
        public string Provider{ get; set; }

        /// <summary>
        /// <p>Artifact type. Valid values: Zip and Folder.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DistType")]
        public string DistType{ get; set; }

        /// <summary>
        /// <p>Object path of the uploaded artifact in the temporary bucket.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TempBucketPath")]
        public string TempBucketPath{ get; set; }

        /// <summary>
        /// <p>Build branch.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RepoBranch")]
        public string RepoBranch{ get; set; }

        /// <summary>
        /// <p>Commit hash.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RepoCommitHash")]
        public string RepoCommitHash{ get; set; }

        /// <summary>
        /// <p>Commit message.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RepoCommitMsg")]
        public string RepoCommitMsg{ get; set; }

        /// <summary>
        /// <p>Build source.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BuildFrom")]
        public string BuildFrom{ get; set; }

        /// <summary>
        /// <p>Template ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TemplateId")]
        public string TemplateId{ get; set; }

        /// <summary>
        /// <p>Build specifications. Currently, the server still reads from edgeone.json. This field is reserved for now.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CiSpec")]
        public string CiSpec{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ZoneId", this.ZoneId);
            this.SetParamSimple(map, prefix + "ProjectId", this.ProjectId);
            this.SetParamSimple(map, prefix + "ViaMeta", this.ViaMeta);
            this.SetParamSimple(map, prefix + "Env", this.Env);
            this.SetParamSimple(map, prefix + "Provider", this.Provider);
            this.SetParamSimple(map, prefix + "DistType", this.DistType);
            this.SetParamSimple(map, prefix + "TempBucketPath", this.TempBucketPath);
            this.SetParamSimple(map, prefix + "RepoBranch", this.RepoBranch);
            this.SetParamSimple(map, prefix + "RepoCommitHash", this.RepoCommitHash);
            this.SetParamSimple(map, prefix + "RepoCommitMsg", this.RepoCommitMsg);
            this.SetParamSimple(map, prefix + "BuildFrom", this.BuildFrom);
            this.SetParamSimple(map, prefix + "TemplateId", this.TemplateId);
            this.SetParamSimple(map, prefix + "CiSpec", this.CiSpec);
        }
    }
}

