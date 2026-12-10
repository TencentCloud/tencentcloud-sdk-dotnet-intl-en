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

namespace TencentCloud.Tke.V20180525.Models
{
    using System.Collections.Generic;

    public class ClusterStatus : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Cluster ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterId")]
        public string ClusterId{ get; set; }

        /// <summary>
        /// Cluster status
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterState")]
        public string ClusterState{ get; set; }

        /// <summary>
        /// Status of nodes in the cluster
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterInstanceState")]
        public string ClusterInstanceState{ get; set; }

        /// <summary>
        /// Indicates whether the monitoring service is enabled for the cluster
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterBMonitor")]
        public bool? ClusterBMonitor{ get; set; }

        /// <summary>
        /// Number of cluster nodes being created. "-1" indicates that the request to obtain the node status timed out. "-2" indicates that the request failed.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterInitNodeNum")]
        public long? ClusterInitNodeNum{ get; set; }

        /// <summary>
        /// Number of running nodes in the cluster. "-1" indicates that the request to obtain the node status timed out. "-2" indicates that the request failed.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterRunningNodeNum")]
        public long? ClusterRunningNodeNum{ get; set; }

        /// <summary>
        /// Number of abnormal nodes in the cluster.  "-1" indicates that the request to obtain the node status timed out. "-2" indicates that the request failed.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterFailedNodeNum")]
        public long? ClusterFailedNodeNum{ get; set; }

        /// <summary>
        /// Number of shutdown nodes in the cluster.  "-1" indicates that the request to obtain the node status timed out. "-2" indicates that the request failed.
        /// Note: this field may return `null`, indicating that no valid value can be found.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterClosedNodeNum")]
        public long? ClusterClosedNodeNum{ get; set; }

        /// <summary>
        /// Number of nodes being shut down in the cluster.  "-1" indicates that the request to obtain the node status timed out. "-2" indicates that the request failed.
        /// Note: this field may return `null`, indicating that no valid value can be found.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterClosingNodeNum")]
        public long? ClusterClosingNodeNum{ get; set; }

        /// <summary>
        /// Indicates whether to enable cluster deletion protection
        /// Note: this field may return `null`, indicating that no valid value can be found.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterDeletionProtection")]
        public bool? ClusterDeletionProtection{ get; set; }

        /// <summary>
        /// Indicates whether the cluster is auditable
        /// Note: this field may return `null`, indicating that no valid value can be found.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterAuditEnabled")]
        public bool? ClusterAuditEnabled{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ClusterId", this.ClusterId);
            this.SetParamSimple(map, prefix + "ClusterState", this.ClusterState);
            this.SetParamSimple(map, prefix + "ClusterInstanceState", this.ClusterInstanceState);
            this.SetParamSimple(map, prefix + "ClusterBMonitor", this.ClusterBMonitor);
            this.SetParamSimple(map, prefix + "ClusterInitNodeNum", this.ClusterInitNodeNum);
            this.SetParamSimple(map, prefix + "ClusterRunningNodeNum", this.ClusterRunningNodeNum);
            this.SetParamSimple(map, prefix + "ClusterFailedNodeNum", this.ClusterFailedNodeNum);
            this.SetParamSimple(map, prefix + "ClusterClosedNodeNum", this.ClusterClosedNodeNum);
            this.SetParamSimple(map, prefix + "ClusterClosingNodeNum", this.ClusterClosingNodeNum);
            this.SetParamSimple(map, prefix + "ClusterDeletionProtection", this.ClusterDeletionProtection);
            this.SetParamSimple(map, prefix + "ClusterAuditEnabled", this.ClusterAuditEnabled);
        }
    }
}

