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

namespace TencentCloud.Tdmysql.V20211122.Models
{
    using System.Collections.Generic;

    public class StandbyDBInstanceRelation : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Primary instance ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrimaryInstanceId")]
        public string PrimaryInstanceId{ get; set; }

        /// <summary>
        /// Primary instance name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrimaryInstanceName")]
        public string PrimaryInstanceName{ get; set; }

        /// <summary>
        /// Region of the primary instance
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrimaryRegion")]
        public string PrimaryRegion{ get; set; }

        /// <summary>
        /// Subnet IP of the primary instance
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrimaryVip")]
        public string PrimaryVip{ get; set; }

        /// <summary>
        /// Port of the primary instance subnet
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrimaryVport")]
        public long? PrimaryVport{ get; set; }

        /// <summary>
        /// Primary instance AZ
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrimaryZones")]
        public string[] PrimaryZones{ get; set; }

        /// <summary>
        /// Primary instance running status
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrimaryStatus")]
        public string PrimaryStatus{ get; set; }

        /// <summary>
        /// Disaster Recovery instance ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecondaryInstanceId")]
        public string SecondaryInstanceId{ get; set; }

        /// <summary>
        /// Disaster Recovery instance name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecondaryInstanceName")]
        public string SecondaryInstanceName{ get; set; }

        /// <summary>
        /// Region of the standby instance
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecondaryRegion")]
        public string SecondaryRegion{ get; set; }

        /// <summary>
        /// Subnet IP of the Disaster Recovery instance
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecondaryVip")]
        public string SecondaryVip{ get; set; }

        /// <summary>
        /// Port of the Disaster Recovery instance subnet
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecondaryVport")]
        public long? SecondaryVport{ get; set; }

        /// <summary>
        /// Disaster Recovery instance availability zone
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecondaryZones")]
        public string[] SecondaryZones{ get; set; }

        /// <summary>
        /// Disaster Recovery instance running status
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecondaryStatus")]
        public string SecondaryStatus{ get; set; }

        /// <summary>
        /// Connection type. Valid values: `log_service`, `raft`.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConnType")]
        public string ConnType{ get; set; }

        /// <summary>
        /// Synchronization type. Valid values: `sync` and `async`.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SyncMode")]
        public string SyncMode{ get; set; }

        /// <summary>
        /// Synchronization status. 1: synchronizing; 2: sync exception
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SyncStatus")]
        public long? SyncStatus{ get; set; }

        /// <summary>
        /// Synchronization status description. Error information when the synchronization status is abnormal.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SyncStatusDesc")]
        public string SyncStatusDesc{ get; set; }

        /// <summary>
        /// Disaster recovery status description. Valid values: "creating", "running", "modifying". Empty if no disaster recovery relationship exists.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StandbyStatus")]
        public string StandbyStatus{ get; set; }

        /// <summary>
        /// Primary instance version
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrimaryCreateVersion")]
        public string PrimaryCreateVersion{ get; set; }

        /// <summary>
        /// Disaster Recovery instance version
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecondaryCreateVersion")]
        public string SecondaryCreateVersion{ get; set; }

        /// <summary>
        /// Latency in seconds
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SyncDelay")]
        public long? SyncDelay{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "PrimaryInstanceId", this.PrimaryInstanceId);
            this.SetParamSimple(map, prefix + "PrimaryInstanceName", this.PrimaryInstanceName);
            this.SetParamSimple(map, prefix + "PrimaryRegion", this.PrimaryRegion);
            this.SetParamSimple(map, prefix + "PrimaryVip", this.PrimaryVip);
            this.SetParamSimple(map, prefix + "PrimaryVport", this.PrimaryVport);
            this.SetParamArraySimple(map, prefix + "PrimaryZones.", this.PrimaryZones);
            this.SetParamSimple(map, prefix + "PrimaryStatus", this.PrimaryStatus);
            this.SetParamSimple(map, prefix + "SecondaryInstanceId", this.SecondaryInstanceId);
            this.SetParamSimple(map, prefix + "SecondaryInstanceName", this.SecondaryInstanceName);
            this.SetParamSimple(map, prefix + "SecondaryRegion", this.SecondaryRegion);
            this.SetParamSimple(map, prefix + "SecondaryVip", this.SecondaryVip);
            this.SetParamSimple(map, prefix + "SecondaryVport", this.SecondaryVport);
            this.SetParamArraySimple(map, prefix + "SecondaryZones.", this.SecondaryZones);
            this.SetParamSimple(map, prefix + "SecondaryStatus", this.SecondaryStatus);
            this.SetParamSimple(map, prefix + "ConnType", this.ConnType);
            this.SetParamSimple(map, prefix + "SyncMode", this.SyncMode);
            this.SetParamSimple(map, prefix + "SyncStatus", this.SyncStatus);
            this.SetParamSimple(map, prefix + "SyncStatusDesc", this.SyncStatusDesc);
            this.SetParamSimple(map, prefix + "StandbyStatus", this.StandbyStatus);
            this.SetParamSimple(map, prefix + "PrimaryCreateVersion", this.PrimaryCreateVersion);
            this.SetParamSimple(map, prefix + "SecondaryCreateVersion", this.SecondaryCreateVersion);
            this.SetParamSimple(map, prefix + "SyncDelay", this.SyncDelay);
        }
    }
}

