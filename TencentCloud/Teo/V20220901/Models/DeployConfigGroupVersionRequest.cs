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

namespace TencentCloud.Teo.V20220901.Models
{
    using System.Collections.Generic;

    public class DeployConfigGroupVersionRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Zone ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneId")]
        public string ZoneId{ get; set; }

        /// <summary>
        /// Environment ID. Please enter the environment ID to which the version needs to be released.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnvId")]
        public string EnvId{ get; set; }

        /// <summary>
        /// Version information to release. You can update versions of multiple different configuration groups at the same time. Each configuration group supports updating only one version at a time.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConfigGroupVersionInfos")]
        public ConfigGroupVersionInfo[] ConfigGroupVersionInfos{ get; set; }

        /// <summary>
        /// Change description. Used to describe the content and reason for this change. Supports up to 100 characters.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ZoneId", this.ZoneId);
            this.SetParamSimple(map, prefix + "EnvId", this.EnvId);
            this.SetParamArrayObj(map, prefix + "ConfigGroupVersionInfos.", this.ConfigGroupVersionInfos);
            this.SetParamSimple(map, prefix + "Description", this.Description);
        }
    }
}

