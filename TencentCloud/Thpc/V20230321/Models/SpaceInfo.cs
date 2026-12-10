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

namespace TencentCloud.Thpc.V20230321.Models
{
    using System.Collections.Generic;

    public class SpaceInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Workspace ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpaceId")]
        public string SpaceId{ get; set; }

        /// <summary>
        /// <p>Workspace category.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpaceClass")]
        public string SpaceClass{ get; set; }

        /// <summary>
        /// <p>Workspace type.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpaceFamily")]
        public string SpaceFamily{ get; set; }

        /// <summary>
        /// <p>Workspace specifications.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpaceType")]
        public string SpaceType{ get; set; }

        /// <summary>
        /// <p>Workspace name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpaceName")]
        public string SpaceName{ get; set; }

        /// <summary>
        /// <p>Workspace status. Valid values: <br><li>PENDING: Creating<br></li><li>LAUNCH_FAILED: Failed to create<br></li><li>ONLINE: Running<br></li><li>ARREARS: Isolated<br></li><li>TERMINATING: Terminating<br></li></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpaceState")]
        public string SpaceState{ get; set; }

        /// <summary>
        /// <p>Workspace billing mode.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpaceChargeType")]
        public string SpaceChargeType{ get; set; }

        /// <summary>
        /// <p>ID of the resource corresponding to the workspace.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceId")]
        public string ResourceId{ get; set; }

        /// <summary>
        /// <p>Auto-renewal flag.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RenewFlag")]
        public string RenewFlag{ get; set; }

        /// <summary>
        /// <p>List of jobs associated with the workspace.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public Tag[] Tags{ get; set; }

        /// <summary>
        /// <p>Creation time.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreatedTime")]
        public string CreatedTime{ get; set; }

        /// <summary>
        /// <p>Expiration time.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpiredTime")]
        public string ExpiredTime{ get; set; }

        /// <summary>
        /// <p>Location of the workspace.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Placement")]
        public Placement Placement{ get; set; }

        /// <summary>
        /// <p>Latest operation on the workspace.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LatestOperation")]
        public string LatestOperation{ get; set; }

        /// <summary>
        /// <p>Latest operation status of the workspace.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LatestOperationState")]
        public string LatestOperationState{ get; set; }

        /// <summary>
        /// <p>Private IP of the instance.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrivateIpAddresses")]
        public string[] PrivateIpAddresses{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SpaceId", this.SpaceId);
            this.SetParamSimple(map, prefix + "SpaceClass", this.SpaceClass);
            this.SetParamSimple(map, prefix + "SpaceFamily", this.SpaceFamily);
            this.SetParamSimple(map, prefix + "SpaceType", this.SpaceType);
            this.SetParamSimple(map, prefix + "SpaceName", this.SpaceName);
            this.SetParamSimple(map, prefix + "SpaceState", this.SpaceState);
            this.SetParamSimple(map, prefix + "SpaceChargeType", this.SpaceChargeType);
            this.SetParamSimple(map, prefix + "ResourceId", this.ResourceId);
            this.SetParamSimple(map, prefix + "RenewFlag", this.RenewFlag);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamSimple(map, prefix + "CreatedTime", this.CreatedTime);
            this.SetParamSimple(map, prefix + "ExpiredTime", this.ExpiredTime);
            this.SetParamObj(map, prefix + "Placement.", this.Placement);
            this.SetParamSimple(map, prefix + "LatestOperation", this.LatestOperation);
            this.SetParamSimple(map, prefix + "LatestOperationState", this.LatestOperationState);
            this.SetParamArraySimple(map, prefix + "PrivateIpAddresses.", this.PrivateIpAddresses);
        }
    }
}

