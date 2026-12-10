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

    public class ClaimRedPacketEvent : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>The ID of the promotion</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PromotionId")]
        public string PromotionId{ get; set; }

        /// <summary>
        /// <p>The Name of the promotion</p>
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
        /// <p>The ID of the red packet</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RedPacketId")]
        public string RedPacketId{ get; set; }

        /// <summary>
        /// <p>The type of red packet, for example, random amount, passcode, standard</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RedPacketType")]
        public string RedPacketType{ get; set; }

        /// <summary>
        /// <p>The amount  in the red packet</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RedPacketAmount")]
        public Amount RedPacketAmount{ get; set; }

        /// <summary>
        /// <p>The custom parameters agreed with RCE. An array of objects in K:V format. e.g.[{"Key": "ApproverName", "Value": "bob"},{"Key":"ApproverPhone","Value": "+86131****5678"}]</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Cust")]
        public Cust[] Cust{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "PromotionId", this.PromotionId);
            this.SetParamSimple(map, prefix + "PromotionName", this.PromotionName);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "InviterUserId", this.InviterUserId);
            this.SetParamSimple(map, prefix + "RedPacketId", this.RedPacketId);
            this.SetParamSimple(map, prefix + "RedPacketType", this.RedPacketType);
            this.SetParamObj(map, prefix + "RedPacketAmount.", this.RedPacketAmount);
            this.SetParamArrayObj(map, prefix + "Cust.", this.Cust);
        }
    }
}

