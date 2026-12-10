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

    public class TerminateWorkspacesRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Workspace ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpaceIds")]
        public string[] SpaceIds{ get; set; }

        /// <summary>
        /// Releases the monthly-subscribed data disks attached to the workspace. true indicates that the monthly-subscribed data disks are released when the workspace is terminated, and false indicates that only the workspace is terminated.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReleasePrepaidDataDisks")]
        public bool? ReleasePrepaidDataDisks{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "SpaceIds.", this.SpaceIds);
            this.SetParamSimple(map, prefix + "ReleasePrepaidDataDisks", this.ReleasePrepaidDataDisks);
        }
    }
}

