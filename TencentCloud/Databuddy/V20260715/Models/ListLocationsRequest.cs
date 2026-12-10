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

    public class ListLocationsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Unique id of the workspace where the call is made. Required.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkspaceId")]
        public string WorkspaceId{ get; set; }

        /// <summary>
        /// <p>Storage location name matching pattern. SQL LIKE syntax is supported.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LocationNamePattern")]
        public string LocationNamePattern{ get; set; }

        /// <summary>
        /// <p>Indicates whether to paginate by snapshot.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SnapshotBased")]
        public bool? SnapshotBased{ get; set; }

        /// <summary>
        /// <p>Snapshot ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SnapshotId")]
        public string SnapshotId{ get; set; }

        /// <summary>
        /// <p>Page number, starting from 1. Optional. Default value: 1.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageNumber")]
        public long? PageNumber{ get; set; }

        /// <summary>
        /// <p>Number of entries per page. Default value: 10. Value range: 1–500.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageSize")]
        public long? PageSize{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "WorkspaceId", this.WorkspaceId);
            this.SetParamSimple(map, prefix + "LocationNamePattern", this.LocationNamePattern);
            this.SetParamSimple(map, prefix + "SnapshotBased", this.SnapshotBased);
            this.SetParamSimple(map, prefix + "SnapshotId", this.SnapshotId);
            this.SetParamSimple(map, prefix + "PageNumber", this.PageNumber);
            this.SetParamSimple(map, prefix + "PageSize", this.PageSize);
        }
    }
}

