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

namespace TencentCloud.Cngw.V20230418.Models
{
    using System.Collections.Generic;

    public class CustomGuardrailBindableResource : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Business resource type.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceType")]
        public string ResourceType{ get; set; }

        /// <summary>
        /// <p>Business resource ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceId")]
        public string ResourceId{ get; set; }

        /// <summary>
        /// <p>Business resource name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceName")]
        public string ResourceName{ get; set; }

        /// <summary>
        /// <p>Business resource access path.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Path")]
        public string Path{ get; set; }

        /// <summary>
        /// <p>Data plane parsing protocol.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Protocol")]
        public string Protocol{ get; set; }

        /// <summary>
        /// <p>All Kong Route IDs corresponding to the business resource. This field is only used for association/troubleshooting. When creating Scope.Resources, still enter the business ResourceId.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RouteIds")]
        public string[] RouteIds{ get; set; }

        /// <summary>
        /// <p>Indicates whether any corresponding Route is occupied by other custom guardrail policies. When querying, pass PolicyId to exclude self-occupancy.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Occupied")]
        public bool? Occupied{ get; set; }

        /// <summary>
        /// <p>Readable names and IDs of the occupying policies, in the format of policy name (policy ID), separated by commas. If the name is unavailable, the ID is used instead. Do not parse the policy primary key from this display field.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OccupiedBy")]
        public string OccupiedBy{ get; set; }

        /// <summary>
        /// <p>Indicates whether the resource can currently be resolved as a supported binding target. This field is independent of Occupied. When selecting, ensure both Supported=true and Occupied=false.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Supported")]
        public bool? Supported{ get; set; }

        /// <summary>
        /// <p>Reason why binding is not supported.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UnsupportedReason")]
        public string UnsupportedReason{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ResourceType", this.ResourceType);
            this.SetParamSimple(map, prefix + "ResourceId", this.ResourceId);
            this.SetParamSimple(map, prefix + "ResourceName", this.ResourceName);
            this.SetParamSimple(map, prefix + "Path", this.Path);
            this.SetParamSimple(map, prefix + "Protocol", this.Protocol);
            this.SetParamArraySimple(map, prefix + "RouteIds.", this.RouteIds);
            this.SetParamSimple(map, prefix + "Occupied", this.Occupied);
            this.SetParamSimple(map, prefix + "OccupiedBy", this.OccupiedBy);
            this.SetParamSimple(map, prefix + "Supported", this.Supported);
            this.SetParamSimple(map, prefix + "UnsupportedReason", this.UnsupportedReason);
        }
    }
}

