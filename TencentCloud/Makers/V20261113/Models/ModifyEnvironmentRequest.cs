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

    public class ModifyEnvironmentRequest : TencentCloud.Common.AbstractModel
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
        /// <p>Identifier of the environment to modify (case-insensitive). Built-in environments: Production and Preview</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Slug")]
        public string Slug{ get; set; }

        /// <summary>
        /// <p>Environment name, 2 to 32 characters. Built-in environments cannot be modified</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>List of associated Git branch rules. glob wildcards are supported, and each rule can contain up to 255 characters. Passing this parameter replaces the entire list, and the rules cannot overlap with those of other environments in the project</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Branches")]
        public string[] Branches{ get; set; }

        /// <summary>
        /// <p>Indicates whether to deploy automatically when associated branches are pushed. This parameter does not take effect for the Production environment</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoDeploy")]
        public bool? AutoDeploy{ get; set; }

        /// <summary>
        /// <p>Environment-specific environment variables. If this parameter is not passed, the variables remain unchanged. If it is passed (including an empty array), all variables are replaced: Variables not in the list are deleted, and new keys are added</p>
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
            this.SetParamSimple(map, prefix + "Slug", this.Slug);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamArraySimple(map, prefix + "Branches.", this.Branches);
            this.SetParamSimple(map, prefix + "AutoDeploy", this.AutoDeploy);
            this.SetParamArrayObj(map, prefix + "EnvVars.", this.EnvVars);
        }
    }
}

