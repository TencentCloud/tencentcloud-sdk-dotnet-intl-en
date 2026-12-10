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

namespace TencentCloud.Mna.V20210119.Models
{
    using System.Collections.Generic;

    public class HardwareInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// device ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeviceId")]
        public string DeviceId{ get; set; }

        /// <summary>
        /// Device name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeviceName")]
        public string DeviceName{ get; set; }

        /// <summary>
        /// Activation time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ActiveTime")]
        public string ActiveTime{ get; set; }

        /// <summary>
        /// Last online time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastOnlineTime")]
        public string LastOnlineTime{ get; set; }

        /// <summary>
        /// Remarks
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// vendor remarks
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VendorDescription")]
        public string VendorDescription{ get; set; }

        /// <summary>
        /// License billing mode: 1. Tenant monthly payment 2. Manufacturer monthly payment 3. Permanent license.
        /// Note: This parameter will be subsequently deprecated. Please use LicensePayMode and Payer for new access.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LicenseChargingMode")]
        public long? LicenseChargingMode{ get; set; }

        /// <summary>
        /// Creation time.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// Hardware Serial Number
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SN")]
        public string SN{ get; set; }

        /// <summary>
        /// Authorization validity period of license 
        /// 0: Monthly authorization 
        /// 1: Permanent license
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LicensePayMode")]
        public long? LicensePayMode{ get; set; }

        /// <summary>
        /// Payer 
        /// 0: Customer payment 
        /// 1: Manufacturer payment
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Payer")]
        public long? Payer{ get; set; }

        /// <summary>
        /// device group ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupId")]
        public string GroupId{ get; set; }

        /// <summary>
        /// Device group name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupName")]
        public string GroupName{ get; set; }

        /// <summary>
        /// No traffic processing method for the device. 0: pay-as-you-go, 1: truncate and accelerate	
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FlowTrunc")]
        public long? FlowTrunc{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DeviceId", this.DeviceId);
            this.SetParamSimple(map, prefix + "DeviceName", this.DeviceName);
            this.SetParamSimple(map, prefix + "ActiveTime", this.ActiveTime);
            this.SetParamSimple(map, prefix + "LastOnlineTime", this.LastOnlineTime);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "VendorDescription", this.VendorDescription);
            this.SetParamSimple(map, prefix + "LicenseChargingMode", this.LicenseChargingMode);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "SN", this.SN);
            this.SetParamSimple(map, prefix + "LicensePayMode", this.LicensePayMode);
            this.SetParamSimple(map, prefix + "Payer", this.Payer);
            this.SetParamSimple(map, prefix + "GroupId", this.GroupId);
            this.SetParamSimple(map, prefix + "GroupName", this.GroupName);
            this.SetParamSimple(map, prefix + "FlowTrunc", this.FlowTrunc);
        }
    }
}

