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

namespace TencentCloud.Intlpartnersmgt.V20220928.Models
{
    using System.Collections.Generic;

    public class QueryVoucherListByUinVoucherItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Voucher ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VoucherId")]
        public string VoucherId{ get; set; }

        /// <summary>
        /// Voucher status
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VoucherStatus")]
        public string VoucherStatus{ get; set; }

        /// <summary>
        /// Voucher value
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalAmount")]
        public float? TotalAmount{ get; set; }

        /// <summary>
        /// Balance
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RemainAmount")]
        public float? RemainAmount{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "VoucherId", this.VoucherId);
            this.SetParamSimple(map, prefix + "VoucherStatus", this.VoucherStatus);
            this.SetParamSimple(map, prefix + "TotalAmount", this.TotalAmount);
            this.SetParamSimple(map, prefix + "RemainAmount", this.RemainAmount);
        }
    }
}

