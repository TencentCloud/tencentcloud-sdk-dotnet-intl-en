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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class DspmApplyOrder : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Application ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrderId")]
        public string OrderId{ get; set; }

        /// <summary>
        /// Identity id.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IdentifyId")]
        public string IdentifyId{ get; set; }

        /// <summary>
        /// Applicant account uin
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApplicantUin")]
        public DspmUinUser ApplicantUin{ get; set; }

        /// <summary>
        /// Asset ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetId")]
        public string AssetId{ get; set; }

        /// <summary>
        /// Asset name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetName")]
        public string AssetName{ get; set; }

        /// <summary>
        /// Region of the asset
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Region")]
        public string Region{ get; set; }

        /// <summary>
        /// Application type. 0: associate an identity. 1: edit an identity. 2: create a temporary identity.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApplyType")]
        public long? ApplyType{ get; set; }

        /// <summary>
        /// Permission request.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Privilege")]
        public DspmDbAccountPrivilege Privilege{ get; set; }

        /// <summary>
        /// Access privilege expiration time calculated from when approval is complete. Temporary account validity. Milliseconds.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ValidatePeriod")]
        public long? ValidatePeriod{ get; set; }

        /// <summary>
        /// Application reason.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Reason")]
        public string Reason{ get; set; }

        /// <summary>
        /// Approval procedure
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApproverSteps")]
        public DspmApproverStep[] ApproverSteps{ get; set; }

        /// <summary>
        /// Management type. 0: ordinary member; 1: administrator.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ManagerType")]
        public long? ManagerType{ get; set; }

        /// <summary>
        /// Personal user information
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Person")]
        public DspmPersonUser Person{ get; set; }

        /// <summary>
        /// Cloud account user information
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubjectUser")]
        public DspmUinUser SubjectUser{ get; set; }

        /// <summary>
        /// Approval status. 0: Pending approval; 1: Approved; 2: Rejected
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public long? Status{ get; set; }

        /// <summary>
        /// Application creation time.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "OrderId", this.OrderId);
            this.SetParamSimple(map, prefix + "IdentifyId", this.IdentifyId);
            this.SetParamObj(map, prefix + "ApplicantUin.", this.ApplicantUin);
            this.SetParamSimple(map, prefix + "AssetId", this.AssetId);
            this.SetParamSimple(map, prefix + "AssetName", this.AssetName);
            this.SetParamSimple(map, prefix + "Region", this.Region);
            this.SetParamSimple(map, prefix + "ApplyType", this.ApplyType);
            this.SetParamObj(map, prefix + "Privilege.", this.Privilege);
            this.SetParamSimple(map, prefix + "ValidatePeriod", this.ValidatePeriod);
            this.SetParamSimple(map, prefix + "Reason", this.Reason);
            this.SetParamArrayObj(map, prefix + "ApproverSteps.", this.ApproverSteps);
            this.SetParamSimple(map, prefix + "ManagerType", this.ManagerType);
            this.SetParamObj(map, prefix + "Person.", this.Person);
            this.SetParamObj(map, prefix + "SubjectUser.", this.SubjectUser);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
        }
    }
}

