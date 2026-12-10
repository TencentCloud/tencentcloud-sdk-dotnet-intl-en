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

namespace TencentCloud.Emr.V20190103.Models
{
    using System.Collections.Generic;

    public class AttachDisksRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// ID of the EMR cluster.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// ID of the cloud disk to be mounted.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiskIds")]
        public string[] DiskIds{ get; set; }

        /// <summary>
        /// Mounting mode. Valid values:
        /// AUTO_RENEW: auto-renewal
        /// ALIGN_DEADLINE: automatic alignment with the expiration time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AlignType")]
        public string AlignType{ get; set; }

        /// <summary>
        /// ID list of the CVM instances to which disks are to be mounted.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CvmInstanceIds")]
        public string[] CvmInstanceIds{ get; set; }

        /// <summary>
        /// Whether to mount newly purchased cloud disks.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateDisk")]
        public bool? CreateDisk{ get; set; }

        /// <summary>
        /// Specifications of newly purchased cloud disks.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiskSpec")]
        public NodeSpecDiskV2 DiskSpec{ get; set; }

        /// <summary>
        /// Optional parameter. If this parameter is not passed, only the mounting operation is performed. If True is passed, the cloud disk is set to be terminated with the CVM upon successful mounting. This parameter is applicable only to pay-as-you-go cloud disks.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeleteWithInstance")]
        public bool? DeleteWithInstance{ get; set; }

        /// <summary>
        /// Name list of services that can be configured when a new disk is mounted.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SelectiveConfServices")]
        public string[] SelectiveConfServices{ get; set; }

        /// <summary>
        /// Disk billing type. Valid values: 1 (monthly subscription) and 3 (committed use).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChargeType")]
        public long? ChargeType{ get; set; }

        /// <summary>
        /// Disk committed use and purchase duration. Valid values: 12, 24, 36, 48, and 60.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UnderWriteDuration")]
        public long? UnderWriteDuration{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamArraySimple(map, prefix + "DiskIds.", this.DiskIds);
            this.SetParamSimple(map, prefix + "AlignType", this.AlignType);
            this.SetParamArraySimple(map, prefix + "CvmInstanceIds.", this.CvmInstanceIds);
            this.SetParamSimple(map, prefix + "CreateDisk", this.CreateDisk);
            this.SetParamObj(map, prefix + "DiskSpec.", this.DiskSpec);
            this.SetParamSimple(map, prefix + "DeleteWithInstance", this.DeleteWithInstance);
            this.SetParamArraySimple(map, prefix + "SelectiveConfServices.", this.SelectiveConfServices);
            this.SetParamSimple(map, prefix + "ChargeType", this.ChargeType);
            this.SetParamSimple(map, prefix + "UnderWriteDuration", this.UnderWriteDuration);
        }
    }
}

