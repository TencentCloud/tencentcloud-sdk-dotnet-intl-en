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

namespace TencentCloud.Databuddy.V20260715.Models
{
    using System.Collections.Generic;

    public class ResourceGroupInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Resource group ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceGroupId")]
        public string ResourceGroupId{ get; set; }

        /// <summary>
        /// <p>Resource group name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceGroupName")]
        public string ResourceGroupName{ get; set; }

        /// <summary>
        /// <p>Resource group status.</p><p>Parameter format: 0 // Unspecified 1 // Pending creation 2 // Creating 3 // Running 4 // Stopped 5 // Stopping 6 // Starting 7 // Updating 8 // Deleting 9 // Deleted 10 // Started by user or automatically started (when a task is submitted and auto start/stop is enabled) 11 // Available: Only for data computing type 12 // Unavailable: Only for data computing type 13 // Failed</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceGroupStatus")]
        public string ResourceGroupStatus{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ResourceGroupId", this.ResourceGroupId);
            this.SetParamSimple(map, prefix + "ResourceGroupName", this.ResourceGroupName);
            this.SetParamSimple(map, prefix + "ResourceGroupStatus", this.ResourceGroupStatus);
        }
    }
}

