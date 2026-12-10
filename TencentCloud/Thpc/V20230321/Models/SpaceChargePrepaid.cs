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

    public class SpaceChargePrepaid : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Purchase duration of the instance, in months. Valid values: 1, 2, 3, 12, 24, and 36. Default value: 1.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Period")]
        public long? Period{ get; set; }

        /// <summary>
        /// Auto-renewal flag. Valid values:
        /// 
        /// NOTIFY_AND_AUTO_RENEW: Notify on expiration and auto-renew
        /// 
        /// NOTIFY_AND_MANUAL_RENEW: Notify on expiration without auto-renewal
        /// 
        /// DISABLE_NOTIFY_AND_MANUAL_RENEW: No notification on expiration and no auto-renewal
        /// 
        /// 
        /// Default value: NOTIFY_AND_MANUAL_RENEW. If this parameter is set to NOTIFY_AND_AUTO_RENEW, the instance will be automatically renewed on a monthly basis upon expiration if the account balance is sufficient.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RenewFlag")]
        public string RenewFlag{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Period", this.Period);
            this.SetParamSimple(map, prefix + "RenewFlag", this.RenewFlag);
        }
    }
}

