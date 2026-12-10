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

namespace TencentCloud.Cynosdb.V20190107.Models
{
    using System.Collections.Generic;

    public class SaveBackupClusterInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Backup id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackupId")]
        public long? BackupId{ get; set; }

        /// <summary>
        /// Cluster ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterId")]
        public string ClusterId{ get; set; }

        /// <summary>
        /// Cluster name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterName")]
        public string ClusterName{ get; set; }

        /// <summary>
        /// Region.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Region")]
        public string Region{ get; set; }

        /// <summary>
        /// Availability zone
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Zone")]
        public string Zone{ get; set; }

        /// <summary>
        /// Backup time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackupTime")]
        public string BackupTime{ get; set; }

        /// <summary>
        /// Database version.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DbVersion")]
        public string DbVersion{ get; set; }

        /// <summary>
        /// Db type. Available values: NORMAL, SERVERLESS
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DbMode")]
        public string DbMode{ get; set; }

        /// <summary>
        /// Cluster status.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterStatus")]
        public string ClusterStatus{ get; set; }

        /// <summary>
        /// Task list
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tasks")]
        public ObjectTask[] Tasks{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "BackupId", this.BackupId);
            this.SetParamSimple(map, prefix + "ClusterId", this.ClusterId);
            this.SetParamSimple(map, prefix + "ClusterName", this.ClusterName);
            this.SetParamSimple(map, prefix + "Region", this.Region);
            this.SetParamSimple(map, prefix + "Zone", this.Zone);
            this.SetParamSimple(map, prefix + "BackupTime", this.BackupTime);
            this.SetParamSimple(map, prefix + "DbVersion", this.DbVersion);
            this.SetParamSimple(map, prefix + "DbMode", this.DbMode);
            this.SetParamSimple(map, prefix + "ClusterStatus", this.ClusterStatus);
            this.SetParamArrayObj(map, prefix + "Tasks.", this.Tasks);
        }
    }
}

