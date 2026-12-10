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

    public class AddLibraDBInstancesRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Availability zone
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Zone")]
        public string Zone{ get; set; }

        /// <summary>
        /// Cluster ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterId")]
        public string ClusterId{ get; set; }

        /// <summary>
        /// CPU cores
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Cpu")]
        public long? Cpu{ get; set; }

        /// <summary>
        /// Memory in GB
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Mem")]
        public long? Mem{ get; set; }

        /// <summary>
        /// Disk size.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageSize")]
        public long? StorageSize{ get; set; }

        /// <summary>
        /// Payment mode
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PayMode")]
        public long? PayMode{ get; set; }

        /// <summary>
        /// Sync object list
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Objects")]
        public Objects Objects{ get; set; }

        /// <summary>
        /// Port used when adding new RO groups, value range [0,65535)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Port")]
        public long? Port{ get; set; }

        /// <summary>
        /// Number of newly-added read-only instances, value range (0,15]
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GoodsNum")]
        public long? GoodsNum{ get; set; }

        /// <summary>
        /// Instance name, string length range [0,64), value range uppercase and lowercase letters, digits 0-9, '_', '-', '.'
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceName")]
        public string InstanceName{ get; set; }

        /// <summary>
        /// Number of replicas
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReplicasNum")]
        public long? ReplicasNum{ get; set; }

        /// <summary>
        /// Value is 'Exclusive' when ReplicasNum>1 or ReplicasNum=1 and Cpu>=32 cores, and 'Common' in other scenarios.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceType")]
        public string InstanceType{ get; set; }

        /// <summary>
        /// Disk type.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageType")]
        public string StorageType{ get; set; }

        /// <summary>
        /// Whether to automatically select a voucher. 1: Yes; 0: No. Default is 0.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoVoucher")]
        public long? AutoVoucher{ get; set; }

        /// <summary>
        /// Order source, string length range [0,64)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrderSource")]
        public string OrderSource{ get; set; }

        /// <summary>
        /// Transaction mode 0-Place order and pay 1-Place order
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DealMode")]
        public long? DealMode{ get; set; }

        /// <summary>
        /// ID of the associated VPC network.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcId")]
        public string VpcId{ get; set; }

        /// <summary>
        /// Subnet ID. If VpcId is set up, SubnetId is required.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubnetId")]
        public string SubnetId{ get; set; }

        /// <summary>
        /// Security group ID. You can specify security groups when creating a read-only instance.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecurityGroupIds")]
        public string[] SecurityGroupIds{ get; set; }

        /// <summary>
        /// Analysis engine version
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LibraDBVersion")]
        public string LibraDBVersion{ get; set; }

        /// <summary>
        /// Purchase period, combined with TimeUnit for the changes to take effect
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimeSpan")]
        public long? TimeSpan{ get; set; }

        /// <summary>
        /// Duration unit, takes effect when combined with TimeSpan. Options: day:d, month:m
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimeUnit")]
        public string TimeUnit{ get; set; }

        /// <summary>
        /// Source instance id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SrcInstanceId")]
        public string SrcInstanceId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Zone", this.Zone);
            this.SetParamSimple(map, prefix + "ClusterId", this.ClusterId);
            this.SetParamSimple(map, prefix + "Cpu", this.Cpu);
            this.SetParamSimple(map, prefix + "Mem", this.Mem);
            this.SetParamSimple(map, prefix + "StorageSize", this.StorageSize);
            this.SetParamSimple(map, prefix + "PayMode", this.PayMode);
            this.SetParamObj(map, prefix + "Objects.", this.Objects);
            this.SetParamSimple(map, prefix + "Port", this.Port);
            this.SetParamSimple(map, prefix + "GoodsNum", this.GoodsNum);
            this.SetParamSimple(map, prefix + "InstanceName", this.InstanceName);
            this.SetParamSimple(map, prefix + "ReplicasNum", this.ReplicasNum);
            this.SetParamSimple(map, prefix + "InstanceType", this.InstanceType);
            this.SetParamSimple(map, prefix + "StorageType", this.StorageType);
            this.SetParamSimple(map, prefix + "AutoVoucher", this.AutoVoucher);
            this.SetParamSimple(map, prefix + "OrderSource", this.OrderSource);
            this.SetParamSimple(map, prefix + "DealMode", this.DealMode);
            this.SetParamSimple(map, prefix + "VpcId", this.VpcId);
            this.SetParamSimple(map, prefix + "SubnetId", this.SubnetId);
            this.SetParamArraySimple(map, prefix + "SecurityGroupIds.", this.SecurityGroupIds);
            this.SetParamSimple(map, prefix + "LibraDBVersion", this.LibraDBVersion);
            this.SetParamSimple(map, prefix + "TimeSpan", this.TimeSpan);
            this.SetParamSimple(map, prefix + "TimeUnit", this.TimeUnit);
            this.SetParamSimple(map, prefix + "SrcInstanceId", this.SrcInstanceId);
        }
    }
}

