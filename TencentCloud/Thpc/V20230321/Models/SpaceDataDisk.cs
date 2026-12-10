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

namespace TencentCloud.Thpc.V20230321.Models
{
    using System.Collections.Generic;

    public class SpaceDataDisk : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Data disk type. For restrictions on data disk types, see [Storage Overview](https://www.tencentcloud.com/document/product/213/4952?from_cn_redirect=1). Valid values: <br />
        /// <li>
        ///   LOCAL_BASIC: local disk<br />
        ///   <li>
        ///     LOCAL_SSD: local SSD disk<br />
        ///     <li>
        ///       LOCAL_NVME: local NVME disk, which is strongly associated with InstanceType and cannot be specified<br />
        ///       <li>
        ///         LOCAL_PRO: local HDD disk, which is strongly associated with InstanceType and cannot be specified<br />
        ///         <li>
        ///           CLOUD_BASIC: basic cloud disk<br />
        ///           <li>
        ///             CLOUD_PREMIUM: premium cloud disk<br />
        ///             <li>
        ///               CLOUD_SSD: SSD cloud disk<br />
        ///               <li>
        ///                 CLOUD_HSSD: enhanced SSD cloud disk<br />
        ///                 <li>
        ///                   CLOUD_TSSD: ultra-fast SSD cloud disk<br />
        ///                   <li>
        ///                     CLOUD_BSSD: general-purpose SSD cloud disk<br /><br />Default value: LOCAL_BASIC.<br /><br />This parameter is invalid for the `ResizeInstanceDisk` API.
        ///                   </li>
        ///                 </li>
        ///               </li>
        ///             </li>
        ///           </li>
        ///         </li>
        ///       </li>
        ///     </li>
        ///   </li>
        /// </li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiskType")]
        public string DiskType{ get; set; }

        /// <summary>
        /// Data disk
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiskId")]
        public string DiskId{ get; set; }

        /// <summary>
        /// Data disk size, in the unit of GB. The minimum adjustment step is 10 GB. The value range varies by data disk type. For specific limits, see [Storage Overview](https://www.tencentcloud.com/document/product/213/4952?from_cn_redirect=1). The default value is 0, indicating that no data disk is purchased. For more limits, see the product documentation.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiskSize")]
        public long? DiskSize{ get; set; }

        /// <summary>
        /// Indicates whether the data disk is terminated along with the instance. Valid values:
        /// <li>TRUE: The data disk is terminated when the instance is terminated. Only postpaid hourly cloud disks are supported.</li>
        /// <li>
        ///   FALSE: The data disk is retained when the instance is terminated.<br />
        ///   Default value: TRUE.<br />
        ///   This parameter is currently only used for the `RunInstances` API.
        /// </li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeleteWithInstance")]
        public bool? DeleteWithInstance{ get; set; }

        /// <summary>
        /// Data disk snapshot ID. The size of the selected data disk snapshot must be smaller than the data disk size.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SnapshotId")]
        public string SnapshotId{ get; set; }

        /// <summary>
        /// Indicates whether the data disk is encrypted. Valid values:
        /// <li>true: encrypted</li>
        /// <li>
        ///   false: not encrypted<br />
        ///   Default value: false.<br />
        ///   This parameter is currently only used for the `RunInstances` API.
        /// </li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Encrypt")]
        public bool? Encrypt{ get; set; }

        /// <summary>
        /// ID of the custom CMK, which is a UUID or a string similar to kms-abcd1234. It is used to encrypt cloud disks.
        /// 
        /// This parameter is currently only used for the `CreateWorkspaces` API.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KmsKeyId")]
        public string KmsKeyId{ get; set; }

        /// <summary>
        /// Cloud disk performance, in MB/s.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ThroughputPerformance")]
        public long? ThroughputPerformance{ get; set; }

        /// <summary>
        /// Burst performance
        /// 
        /// Note: This feature is in beta.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BurstPerformance")]
        public bool? BurstPerformance{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DiskType", this.DiskType);
            this.SetParamSimple(map, prefix + "DiskId", this.DiskId);
            this.SetParamSimple(map, prefix + "DiskSize", this.DiskSize);
            this.SetParamSimple(map, prefix + "DeleteWithInstance", this.DeleteWithInstance);
            this.SetParamSimple(map, prefix + "SnapshotId", this.SnapshotId);
            this.SetParamSimple(map, prefix + "Encrypt", this.Encrypt);
            this.SetParamSimple(map, prefix + "KmsKeyId", this.KmsKeyId);
            this.SetParamSimple(map, prefix + "ThroughputPerformance", this.ThroughputPerformance);
            this.SetParamSimple(map, prefix + "BurstPerformance", this.BurstPerformance);
        }
    }
}

