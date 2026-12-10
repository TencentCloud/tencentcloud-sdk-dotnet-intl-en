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

namespace TencentCloud.Cfs.V20190719.Models
{
    using System.Collections.Generic;

    public class DescribeCfsSnapshotsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// File system ID, which can be obtained through [DescribeCfsFileSystems](https://www.tencentcloud.com/document/product/582/38170?from_cn_redirect=1).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileSystemId")]
        public string FileSystemId{ get; set; }

        /// <summary>
        /// Snapshot ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SnapshotId")]
        public string SnapshotId{ get; set; }

        /// <summary>
        /// Pagination offset. Default value: 0.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public ulong? Offset{ get; set; }

        /// <summary>
        /// Page size. Default value: 20.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public ulong? Limit{ get; set; }

        /// <summary>
        /// Filter criteria.
        /// <br>SnapshotId - Array of String - optional - (Filter criteria) Filters by snapshot ID.
        /// <br>SnapshotName - Array of String - optional - (Filter criteria) Filters by snapshot name.
        /// <br>FileSystemId - Array of String - optional - (Filter criteria) Filters by file system ID.
        /// <br>FsName - Array of String - optional - (Filter criteria) Filters by file system name.
        /// <br>Status - Array of String - optional - (Filter criteria) Filters by snapshot status. Status categories: creating: Creating | available: Running | deleting: Deleting | rollbacking_new: Creating a new file system from the snapshot | create-failed: Failed to create.
        /// <br>tag-key - Array of String - optional - (Filter criteria) Filters by tag key.
        /// <br>tag:tag-key - Array of String - optional - (Filter criteria) Filters by tag key-value pair. Replace tag-key with the actual tag key.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Filters")]
        public Filter[] Filters{ get; set; }

        /// <summary>
        /// Sort by creation time.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrderField")]
        public string OrderField{ get; set; }

        /// <summary>
        /// Sort order: ascending or descending.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Order")]
        public string Order{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "FileSystemId", this.FileSystemId);
            this.SetParamSimple(map, prefix + "SnapshotId", this.SnapshotId);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamArrayObj(map, prefix + "Filters.", this.Filters);
            this.SetParamSimple(map, prefix + "OrderField", this.OrderField);
            this.SetParamSimple(map, prefix + "Order", this.Order);
        }
    }
}

