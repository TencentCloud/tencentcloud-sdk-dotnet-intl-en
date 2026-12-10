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

namespace TencentCloud.Lke.V20231130.Models
{
    using System.Collections.Generic;

    public class ListModelRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Application type; knowledge_qa - knowledge Q&A management; summary - knowledge summary; classifys - knowledge label extraction.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppType")]
        public string AppType{ get; set; }

        /// <summary>
        /// Application mode standard: standard; agent; single_workflow.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Pattern")]
        public string Pattern{ get; set; }

        /// <summary>
        /// Model category: 
        /// Generate: Generative model
        /// Thought: Thinking model
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelCategory")]
        public string ModelCategory{ get; set; }

        /// <summary>
        /// Login to user's root account (required in integrator mode).	
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LoginUin")]
        public string LoginUin{ get; set; }

        /// <summary>
        /// Login to user's sub-account (required in integrator mode).	
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LoginSubAccountUin")]
        public string LoginSubAccountUin{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AppType", this.AppType);
            this.SetParamSimple(map, prefix + "Pattern", this.Pattern);
            this.SetParamSimple(map, prefix + "ModelCategory", this.ModelCategory);
            this.SetParamSimple(map, prefix + "LoginUin", this.LoginUin);
            this.SetParamSimple(map, prefix + "LoginSubAccountUin", this.LoginSubAccountUin);
        }
    }
}

