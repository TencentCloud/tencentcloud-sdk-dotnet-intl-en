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

    public class ListLocationsRsp : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// List of storage location details
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Locations")]
        public LocationInfo[] Locations{ get; set; }

        /// <summary>
        /// Total number of results
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalCount")]
        public long? TotalCount{ get; set; }

        /// <summary>
        /// Snapshot ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SnapshotId")]
        public string SnapshotId{ get; set; }

        /// <summary>
        /// Storage location + subscription flattened list (same order and length as Locations; Frontend prioritizes this field); Subscription status determination: FileEventSubscription not empty means enabled
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Items")]
        public ListLocationItem[] Items{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArrayObj(map, prefix + "Locations.", this.Locations);
            this.SetParamSimple(map, prefix + "TotalCount", this.TotalCount);
            this.SetParamSimple(map, prefix + "SnapshotId", this.SnapshotId);
            this.SetParamArrayObj(map, prefix + "Items.", this.Items);
        }
    }
}

