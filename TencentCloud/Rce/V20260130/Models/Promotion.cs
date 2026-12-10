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

namespace TencentCloud.Rce.V20260130.Models
{
    using System.Collections.Generic;

    public class Promotion : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>The ID of the promotion</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PromotionId")]
        public string PromotionId{ get; set; }

        /// <summary>
        /// <p>The name of the promotion</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PromotionName")]
        public string PromotionName{ get; set; }

        /// <summary>
        /// <p>The description of the promotion</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>The ID of the inviter</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InviterUserId")]
        public string InviterUserId{ get; set; }

        /// <summary>
        /// <p>The coupon(s) associated with the promotion</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Coupon")]
        public Coupon Coupon{ get; set; }

        /// <summary>
        /// <p>The point(s) associated with the promotion</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreditPoint")]
        public CreditPoint CreditPoint{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "PromotionId", this.PromotionId);
            this.SetParamSimple(map, prefix + "PromotionName", this.PromotionName);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "InviterUserId", this.InviterUserId);
            this.SetParamObj(map, prefix + "Coupon.", this.Coupon);
            this.SetParamObj(map, prefix + "CreditPoint.", this.CreditPoint);
        }
    }
}

