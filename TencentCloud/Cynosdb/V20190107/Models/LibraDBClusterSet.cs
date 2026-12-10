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

    public class LibraDBClusterSet : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// User ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppId")]
        public long? AppId{ get; set; }

        /// <summary>
        /// Cluster ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterId")]
        public string ClusterId{ get; set; }

        /// <summary>
        /// Cluster name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterName")]
        public string ClusterName{ get; set; }

        /// <summary>
        /// Creation time.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// cynos version
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CynosVersion")]
        public string CynosVersion{ get; set; }

        /// <summary>
        /// Version tag
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CynosVersionTag")]
        public string CynosVersionTag{ get; set; }

        /// <summary>
        /// Database version.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DbVersion")]
        public string DbVersion{ get; set; }

        /// <summary>
        /// Instance count
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceNum")]
        public long? InstanceNum{ get; set; }

        /// <summary>
        /// Whether to freeze
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsFreeze")]
        public string IsFreeze{ get; set; }

        /// <summary>
        /// Network address.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetAddrs")]
        public NetAddr[] NetAddrs{ get; set; }

        /// <summary>
        /// Payment mode
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PayMode")]
        public long? PayMode{ get; set; }

        /// <summary>
        /// Expiration time.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PeriodEndTime")]
        public string PeriodEndTime{ get; set; }

        /// <summary>
        /// Project ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProjectID")]
        public long? ProjectID{ get; set; }

        /// <summary>
        /// Region.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Region")]
        public string Region{ get; set; }

        /// <summary>
        /// Auto-renewal flag. 1: automatic renewal. 0: non-renewal upon expiration.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RenewFlag")]
        public long? RenewFlag{ get; set; }

        /// <summary>
        /// Status.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// Status description.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StatusDesc")]
        public string StatusDesc{ get; set; }

        /// <summary>
        /// Storage size in GB.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Storage")]
        public long? Storage{ get; set; }

        /// <summary>
        /// Subnet ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubnetId")]
        public string SubnetId{ get; set; }

        /// <summary>
        /// Task list
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tasks")]
        public ObjectTask[] Tasks{ get; set; }

        /// <summary>
        /// Account ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uin")]
        public string Uin{ get; set; }

        /// <summary>
        /// VIP address
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Vip")]
        public string Vip{ get; set; }

        /// <summary>
        /// Unique ID of VPC
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcId")]
        public string VpcId{ get; set; }

        /// <summary>
        /// vport.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Vport")]
        public long? Vport{ get; set; }

        /// <summary>
        /// Update time.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }

        /// <summary>
        /// Primary AZ.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MasterZone")]
        public string MasterZone{ get; set; }

        /// <summary>
        /// Physical AZ
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PhysicalZone")]
        public string PhysicalZone{ get; set; }

        /// <summary>
        /// Availability zone
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Zone")]
        public string Zone{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AppId", this.AppId);
            this.SetParamSimple(map, prefix + "ClusterId", this.ClusterId);
            this.SetParamSimple(map, prefix + "ClusterName", this.ClusterName);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "CynosVersion", this.CynosVersion);
            this.SetParamSimple(map, prefix + "CynosVersionTag", this.CynosVersionTag);
            this.SetParamSimple(map, prefix + "DbVersion", this.DbVersion);
            this.SetParamSimple(map, prefix + "InstanceNum", this.InstanceNum);
            this.SetParamSimple(map, prefix + "IsFreeze", this.IsFreeze);
            this.SetParamArrayObj(map, prefix + "NetAddrs.", this.NetAddrs);
            this.SetParamSimple(map, prefix + "PayMode", this.PayMode);
            this.SetParamSimple(map, prefix + "PeriodEndTime", this.PeriodEndTime);
            this.SetParamSimple(map, prefix + "ProjectID", this.ProjectID);
            this.SetParamSimple(map, prefix + "Region", this.Region);
            this.SetParamSimple(map, prefix + "RenewFlag", this.RenewFlag);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "StatusDesc", this.StatusDesc);
            this.SetParamSimple(map, prefix + "Storage", this.Storage);
            this.SetParamSimple(map, prefix + "SubnetId", this.SubnetId);
            this.SetParamArrayObj(map, prefix + "Tasks.", this.Tasks);
            this.SetParamSimple(map, prefix + "Uin", this.Uin);
            this.SetParamSimple(map, prefix + "Vip", this.Vip);
            this.SetParamSimple(map, prefix + "VpcId", this.VpcId);
            this.SetParamSimple(map, prefix + "Vport", this.Vport);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamSimple(map, prefix + "MasterZone", this.MasterZone);
            this.SetParamSimple(map, prefix + "PhysicalZone", this.PhysicalZone);
            this.SetParamSimple(map, prefix + "Zone", this.Zone);
        }
    }
}

