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

namespace TencentCloud.Billing.V20180709.Models
{
    using System.Collections.Generic;

    public class BudgetOperationLogEntity : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Payer Uin
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PayerUin")]
        public ulong? PayerUin{ get; set; }

        /// <summary>
        /// User Uin
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OwnerUin")]
        public ulong? OwnerUin{ get; set; }

        /// <summary>
        /// Operation user Uin
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OperateUin")]
        public ulong? OperateUin{ get; set; }

        /// <summary>
        /// Date
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BillDay")]
        public ulong? BillDay{ get; set; }

        /// <summary>
        /// month
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BillMonth")]
        public string BillMonth{ get; set; }

        /// <summary>
        /// Modify type: ADD (add new), UPDATE (update), DELETE (delete)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Action")]
        public string Action{ get; set; }

        /// <summary>
        /// modification information
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiffValue")]
        public BudgetInfoDiffEntity[] DiffValue{ get; set; }

        /// <summary>
        /// Creation time.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// Modification time.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }

        /// <summary>
        /// Modify channel: CONSOLE/API
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OperationChannel")]
        public string OperationChannel{ get; set; }

        /// <summary>
        /// Budget project id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BudgetId")]
        public string BudgetId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "PayerUin", this.PayerUin);
            this.SetParamSimple(map, prefix + "OwnerUin", this.OwnerUin);
            this.SetParamSimple(map, prefix + "OperateUin", this.OperateUin);
            this.SetParamSimple(map, prefix + "BillDay", this.BillDay);
            this.SetParamSimple(map, prefix + "BillMonth", this.BillMonth);
            this.SetParamSimple(map, prefix + "Action", this.Action);
            this.SetParamArrayObj(map, prefix + "DiffValue.", this.DiffValue);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamSimple(map, prefix + "OperationChannel", this.OperationChannel);
            this.SetParamSimple(map, prefix + "BudgetId", this.BudgetId);
        }
    }
}

