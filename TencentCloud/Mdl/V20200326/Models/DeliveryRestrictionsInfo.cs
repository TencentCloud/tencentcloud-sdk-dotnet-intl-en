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

namespace TencentCloud.Mdl.V20200326.Models
{
    using System.Collections.Generic;

    public class DeliveryRestrictionsInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Corresponds to SCTE-35 web_delivery_allowed_flag parameter.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WebDeliveryAllowed")]
        public string WebDeliveryAllowed{ get; set; }

        /// <summary>
        /// Corresponds to SCTE-35 no_regional_blackout_flag parameter.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NoRegionalBlackout")]
        public string NoRegionalBlackout{ get; set; }

        /// <summary>
        /// Corresponds to SCTE-35 archive_allowed_flag.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ArchiveAllowed")]
        public string ArchiveAllowed{ get; set; }

        /// <summary>
        /// Corresponds to SCTE-35 device_restrictions parameter.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeviceRestrictions")]
        public string DeviceRestrictions{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "WebDeliveryAllowed", this.WebDeliveryAllowed);
            this.SetParamSimple(map, prefix + "NoRegionalBlackout", this.NoRegionalBlackout);
            this.SetParamSimple(map, prefix + "ArchiveAllowed", this.ArchiveAllowed);
            this.SetParamSimple(map, prefix + "DeviceRestrictions", this.DeviceRestrictions);
        }
    }
}

