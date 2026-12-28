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

    public class CreateEnvironmentRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Makers site ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneId")]
        public string ZoneId{ get; set; }

        /// <summary>
        /// <p>Project ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProjectId")]
        public string ProjectId{ get; set; }

        /// <summary>
        /// <p>Environment name, 2–32 characters</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>Environment identifier, 2–32 characters. Only letters, digits, and hyphens are supported, and it must start and end with a letter or digit. It is unique within a project (case-insensitive). If not passed, it is automatically generated from Name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Slug")]
        public string Slug{ get; set; }

        /// <summary>
        /// <p>List of associated Git branch rules. glob wildcards are supported, and each rule can contain up to 255 characters. Branch rules cannot overlap with those of other environments in the project. If not passed, it is empty by default.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Branches")]
        public string[] Branches{ get; set; }

        /// <summary>
        /// <p>Whether to automatically deploy when a push is made to the associated branch. Default value: false.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoDeploy")]
        public bool? AutoDeploy{ get; set; }

        /// <summary>
        /// <p>Environment-specific environment variables. After creation, the scope is fixed to the current environment.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnvVars")]
        public EnvironmentVariableInput[] EnvVars{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ZoneId", this.ZoneId);
            this.SetParamSimple(map, prefix + "ProjectId", this.ProjectId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Slug", this.Slug);
            this.SetParamArraySimple(map, prefix + "Branches.", this.Branches);
            this.SetParamSimple(map, prefix + "AutoDeploy", this.AutoDeploy);
            this.SetParamArrayObj(map, prefix + "EnvVars.", this.EnvVars);
        }
    }
}

