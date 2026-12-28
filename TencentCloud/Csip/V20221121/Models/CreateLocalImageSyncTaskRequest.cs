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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class CreateLocalImageSyncTaskRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Member id of the group account.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemberId")]
        public string[] MemberId{ get; set; }

        /// <summary>
        /// <p>Sync mode.</p><p>Valid values:</p><ul><li>CLUSTER: Sync by cluster</li><li>ALL: Full sync</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SyncMode")]
        public string SyncMode{ get; set; }

        /// <summary>
        /// <p>CaMd5 of the cluster to sync.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterCaMd5")]
        public string[] ClusterCaMd5{ get; set; }

        /// <summary>
        /// <p>CaMd5 of the cluster excluded from sync.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExcludeClusterCaMd5")]
        public string[] ExcludeClusterCaMd5{ get; set; }

        /// <summary>
        /// <p>Filter.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Filter")]
        public Filter Filter{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "MemberId.", this.MemberId);
            this.SetParamSimple(map, prefix + "SyncMode", this.SyncMode);
            this.SetParamArraySimple(map, prefix + "ClusterCaMd5.", this.ClusterCaMd5);
            this.SetParamArraySimple(map, prefix + "ExcludeClusterCaMd5.", this.ExcludeClusterCaMd5);
            this.SetParamObj(map, prefix + "Filter.", this.Filter);
        }
    }
}

