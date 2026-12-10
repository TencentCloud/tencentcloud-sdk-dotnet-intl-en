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

namespace TencentCloud.Mps.V20190612.Models
{
    using System.Collections.Generic;

    public class AwsS3FileUploadTrigger : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// The AWS S3 bucket bound to the scheme.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("S3Bucket")]
        public string S3Bucket{ get; set; }

        /// <summary>
        /// The region of the AWS S3 bucket.  us-east-1  
        /// eu-west-3
        /// </summary>
        [Newtonsoft.Json.JsonProperty("S3Region")]
        public string S3Region{ get; set; }

        /// <summary>
        /// The bucket directory bound. It must be an absolute path that starts and ends with `/`, such as `/movie/201907/`. If you do not specify this, the root directory will be bound.	
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Dir")]
        public string Dir{ get; set; }

        /// <summary>
        /// The file formats that will trigger the scheme, such as ["mp4", "flv", "mov"]. If you do not specify this, the upload of files in any format will trigger the scheme.	
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Formats")]
        public string[] Formats{ get; set; }

        /// <summary>
        /// Secret key ID of the bound AWS S3 bucket.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("S3SecretId")]
        public string S3SecretId{ get; set; }

        /// <summary>
        /// Secret Key of the bound AWS S3 bucket.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("S3SecretKey")]
        public string S3SecretKey{ get; set; }

        /// <summary>
        /// SQS event queue bound to the AWS S3 bucket.
        /// Note: The queue and bucket need to be in the same region.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AwsSQS")]
        public AwsSQS AwsSQS{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "S3Bucket", this.S3Bucket);
            this.SetParamSimple(map, prefix + "S3Region", this.S3Region);
            this.SetParamSimple(map, prefix + "Dir", this.Dir);
            this.SetParamArraySimple(map, prefix + "Formats.", this.Formats);
            this.SetParamSimple(map, prefix + "S3SecretId", this.S3SecretId);
            this.SetParamSimple(map, prefix + "S3SecretKey", this.S3SecretKey);
            this.SetParamObj(map, prefix + "AwsSQS.", this.AwsSQS);
        }
    }
}

